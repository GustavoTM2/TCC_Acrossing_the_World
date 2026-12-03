using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class WalkPortraitCheck
{
    static readonly string[] Controllers = {
        "Assets/TCCBrasil/Gerados/Lucas_Movimento.controller", "Assets/TCCEgito/Gerados/Amira_Movimento.controller",
        "Assets/TCCExploracao/Gerados/Kenji.controller","Assets/TCCItalia/Programacao/Resources/ItaliaPronta/SofiaRestaurante.controller"};
    static readonly string[] Models = {"Assets/TCCBrasil/Arte/Lucas/Lucas_Caminhada.fbx","Assets/TCCEgito/Arte/Amira/Amira_Caminhada.fbx",
        "Assets/TCCExploracao/Arte/Kenji/Kenji_Caminhada.fbx","Assets/TCCItalia/Programacao/Resources/ItaliaPronta/SofiaAnimada.prefab"};
    public static void Measure()
    {
        for (int i=0;i<4;i++) {
            var model = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Models[i]));
            var an=model.GetComponentInChildren<Animator>();
            var root=an?an.transform:model.transform;
            var states=AssetDatabase.LoadAssetAtPath<AnimatorController>(Controllers[i]).layers[0].stateMachine.states;
            var clip=(AnimationClip)states.First(s=>s.state.name.StartsWith("Caminh")).state.motion;
            var idle=(AnimationClip)states.First(s=>!s.state.name.StartsWith("Caminh")).state.motion;
            var bones=root.GetComponentsInChildren<Transform>();
            var feet=new[]{bones.First(t=>t.name=="pe.l" || t.name=="feet.l"),bones.First(t=>t.name=="pe.r" || t.name=="feet.r")};
            idle.SampleAnimation(root.gameObject,0);
            float leg=Vector3.Distance(feet[0].position,feet[0].parent.position)+Vector3.Distance(feet[0].parent.position,feet[0].parent.parent.position);
            Debug.Log("RIG "+i+" leg="+leg+" idle feet="+(feet[0].position-feet[1].position)/leg+" root forward="+root.forward);
            for(int s=0;s<17;s++){clip.SampleAnimation(root.gameObject,clip.length*s/16);Debug.Log("STEP "+i+" "+s+" "+((feet[0].position-model.transform.position)/leg).ToString("F3")+" "+((feet[1].position-model.transform.position)/leg).ToString("F3")+" duration="+clip.length);}
            UnityEngine.Object.DestroyImmediate(model);
        }
    }
}
