using UnityEngine;
using System.Linq;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Viaggio.Italia {
public sealed partial class ItaliaFase {
    float restaurantYaw=17f, restaurantPitch=12f;
    int restaurantInspect;
    Transform[] restaurantDisplays;
    Quaternion RestaurantRotation => Quaternion.Euler(restaurantPitch,restaurantYaw,0f);

    void ReadRestaurantCamera(){
        restaurantInspect=0;
        Vector2 delta=Vector2.zero;
        bool orbit=false,reset=false;
#if ENABLE_INPUT_SYSTEM
        var keyboard=Keyboard.current;
        if(keyboard!=null){
            if(keyboard.digit1Key.isPressed)restaurantInspect=1;
            else if(keyboard.digit2Key.isPressed)restaurantInspect=2;
            else if(keyboard.digit3Key.isPressed)restaurantInspect=3;
            reset=keyboard.rKey.wasPressedThisFrame;
        }
        var mouse=Mouse.current;
        if(mouse!=null){orbit=mouse.rightButton.isPressed;delta=mouse.delta.ReadValue();}
#else
        if(Input.GetKey(KeyCode.Alpha1))restaurantInspect=1;
        else if(Input.GetKey(KeyCode.Alpha2))restaurantInspect=2;
        else if(Input.GetKey(KeyCode.Alpha3))restaurantInspect=3;
        reset=Input.GetKeyDown(KeyCode.R);
        orbit=Input.GetMouseButton(1);
        delta=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*12f;
#endif
        if(reset){restaurantYaw=17f;restaurantPitch=12f;}
        if(orbit && restaurantInspect==0){
            restaurantYaw=Mathf.Repeat(restaurantYaw+delta.x*.22f,360f);
            restaurantPitch=Mathf.Clamp(restaurantPitch-delta.y*.19f,-20f,42f);
        }
        if(restaurantInspect==0)cameraFase.transform.rotation=RestaurantRotation;
    }

    Vector3 RestaurantSafeEye(Vector3 focus,Vector3 desired){
        var area=restaurantWalkArea;
        const float margin=.32f;
        if(area.size.x>margin*2f && area.size.z>margin*2f){
            desired.x=Mathf.Clamp(desired.x,area.min.x+margin,area.max.x-margin);
            desired.z=Mathf.Clamp(desired.z,area.min.z+margin,area.max.z-margin);
            desired.y=Mathf.Clamp(desired.y,area.max.y+.5f,area.max.y+3.2f);
        }
        var offset=desired-focus;
        float distance=offset.magnitude;
        if(distance<.001f)return desired;
        var direction=offset/distance;
        foreach(var wall in restaurantCameraWalls){
            if(!wall || !wall.enabled)continue;
            if(wall.Raycast(new Ray(focus,direction),out var hit,distance))
                distance=Mathf.Min(distance,Mathf.Max(.03f,hit.distance-margin));
        }
        return focus+direction*distance;
    }

    Vector3 RestaurantCameraPosition(){
        cameraFase.fieldOfView=restaurantInspect!=0 ? 60f : 55f;
        if(restaurantInspect!=0 && mode==Mode.Explore){
            if(restaurantDisplays==null){
                var objects=gameObject.scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>(true)).ToArray();
                restaurantDisplays=new[]{"Telas N24","Box","Equipe"}.Select(n=>objects.FirstOrDefault(t=>t.name==n)).ToArray();
            }
            var subject=restaurantDisplays[restaurantInspect-1];
            if(subject){
                var rs=subject.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).ToArray();
                if(restaurantInspect>1){
                    string materialName=subject.name;
                    var photo=rs.Where(r=>r.sharedMaterials.Any(m=>m && m.name==materialName)).ToArray();
                    if(photo.Length>0)rs=photo;
                }
                if(rs.Length>0){
                    var bounds=rs[0].bounds;foreach(var r in rs)bounds.Encapsulate(r.bounds);
                    Vector3 aim=bounds.center;
                    // TVs e o quadro Equipe estao na parede de X positivo;
                    // o quadro Box fica na parede de Z positivo.
                    Vector3 inward=restaurantInspect==2?Vector3.back:Vector3.left;
                    float width=restaurantInspect==2?bounds.size.x:bounds.size.z;
                    float halfV=Mathf.Tan(cameraFase.fieldOfView*.5f*Mathf.Deg2Rad);
                    float distance=Mathf.Max(2.1f,Mathf.Max(width/(2f*halfV*Mathf.Max(.6f,cameraFase.aspect)),bounds.size.y/(2f*halfV))*1.30f);
                    var focus=aim+inward*.12f;
                    var desired=aim+inward*distance+Vector3.down*(restaurantInspect==1?.3f:0f);
                    var eye=RestaurantSafeEye(focus,desired);
                    cameraFase.transform.rotation=Quaternion.LookRotation(aim-eye,Vector3.up);
                    return eye;
                }
            }
        }
        var focusPlayer=player.position+Vector3.up*1.35f;
        var rotation=RestaurantRotation;
        var position=RestaurantSafeEye(focusPlayer,focusPlayer-rotation*Vector3.forward*3.75f);
        // A camera continua olhando para Sofia mesmo quando encurta perto da parede.
        cameraFase.transform.rotation=Quaternion.LookRotation(focusPlayer-position,Vector3.up);
        return position;
    }
}
}