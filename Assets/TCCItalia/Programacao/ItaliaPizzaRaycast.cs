using UnityEngine;

namespace Viaggio.Italia
{
    // Converte a área virtual da IMGUI em superfícies físicas invisíveis.
    // Não usa a câmera do cenário: a bancada é desenhada em 1000 x 600.
    internal sealed class ItaliaPizzaRaycast
    {
        private const int Layer = 29;
        private const int Mask = 1 << Layer;
        private const float Scale = .01f;
        private const float Depth = -10000f;
        private const float Padding = .002f;
        private readonly GameObject root;
        private readonly BoxCollider boardCollider;
        private readonly SphereCollider pizzaCollider;

        internal ItaliaPizzaRaycast(Rect board, Rect pie)
        {
            root = new GameObject("Italia_Raycast_Pizza");
            root.layer = Layer;

            var boardObject = CreateTarget("Collider_Bancada", board.center, Depth);
            boardCollider = boardObject.AddComponent<BoxCollider>();
            boardCollider.size = new Vector3(board.width * Scale + 2 * Padding,
                board.height * Scale + 2 * Padding, .1f);
            boardCollider.isTrigger = true;

            var pizzaObject = CreateTarget("Collider_Pizza", pie.center, Depth - 10f);
            pizzaCollider = pizzaObject.AddComponent<SphereCollider>();
            pizzaCollider.radius = pie.width * .425f * Scale + Padding;
            pizzaCollider.isTrigger = true;

            // Garante que os colliders recém-criados sejam consultáveis neste frame.
            Physics.SyncTransforms();
        }

        private GameObject CreateTarget(string name, Vector2 center, float depth)
        {
            var target = new GameObject(name);
            target.layer = Layer;
            target.transform.SetParent(root.transform, false);
            target.transform.position = WorldPoint(center, depth);
            return target;
        }

        private static Vector3 WorldPoint(Vector2 point, float depth)
        {
            return new Vector3(point.x * Scale, -point.y * Scale, depth);
        }

        internal static Vector2 ScreenToCounter(Vector2 screen)
        {
            return new Vector2(1000f * screen.x / Screen.width,
                600f * (1f - screen.y / Screen.height));
        }

        private static bool Hits(Vector2 point, Collider target)
        {
            if (!target) return false;
            var ray = new Ray(WorldPoint(point, target.transform.position.z - 2f), Vector3.forward);
            return Physics.Raycast(ray, out RaycastHit hit, 4f, Mask,
                QueryTriggerInteraction.Collide) && hit.collider == target;
        }

        internal bool HitsBoard(Vector2 point) => Hits(point, boardCollider);
        internal bool HitsPizza(Vector2 point) => Hits(point, pizzaCollider);

        internal void Dispose()
        {
            if (!root) return;
            root.SetActive(false);
            Object.Destroy(root);
        }
    }
}
