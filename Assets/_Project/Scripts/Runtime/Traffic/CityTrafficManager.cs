using System.Collections.Generic;
using UnityEngine;

namespace AmericanDiesel.Runtime.Traffic
{
    /// <summary>
    /// Spawns and manages believable multi-lane city & industrial AI traffic across Harbor City
    /// within Android tablet CPU/draw-call budgets.
    /// </summary>
    public class CityTrafficManager : MonoBehaviour
    {
        private readonly List<AiTrafficVehicle> _activeVehicles = new List<AiTrafficVehicle>();

        public IReadOnlyList<AiTrafficVehicle> ActiveVehicles => _activeVehicles;

        public void SpawnCityTrafficFleet(
            Shader litShader,
            TrafficLightIntersection[] intersections,
            Vector3[][] laneLoops)
        {
            if (laneLoops == null || laneLoops.Length == 0) return;

            Color[] carPalette = new Color[]
            {
                new Color(0.16f, 0.24f, 0.38f), // Slate Blue Sedan
                new Color(0.76f, 0.78f, 0.80f), // Silver SUV
                new Color(0.68f, 0.14f, 0.14f), // Crimson Pickup
                new Color(0.92f, 0.92f, 0.90f), // White Delivery Box Van
                new Color(0.22f, 0.24f, 0.26f), // Charcoal Sedan
                new Color(0.20f, 0.42f, 0.28f)  // Forest Pickup
            };

            TrafficVehicleClass[] classes = new TrafficVehicleClass[]
            {
                TrafficVehicleClass.CitySedan,
                TrafficVehicleClass.CitySuv,
                TrafficVehicleClass.PickupTruck,
                TrafficVehicleClass.LocalBoxVan
            };

            int colorIdx = 0;
            for (int lane = 0; lane < laneLoops.Length; lane++)
            {
                Vector3[] loop = laneLoops[lane];
                if (loop == null || loop.Length < 2) continue;

                // Spawn 2 spaced vehicles per city arterial loop
                for (int k = 0; k < 2; k++)
                {
                    TrafficVehicleClass vClass = classes[(lane + k) % classes.Length];
                    Color bodyColor = carPalette[colorIdx++ % carPalette.Length];
                    int startWp = (k * (loop.Length / 2)) % loop.Length;
                    float speed = vClass == TrafficVehicleClass.LocalBoxVan ? 10.5f : 12.8f;

                    AiTrafficVehicle agent = CreateTrafficVehicle(
                        $"CityAI_{vClass}_{lane}_{k}",
                        vClass,
                        bodyColor,
                        litShader,
                        loop,
                        intersections,
                        speed,
                        startWp);

                    _activeVehicles.Add(agent);
                }
            }
        }

        private AiTrafficVehicle CreateTrafficVehicle(
            string goName,
            TrafficVehicleClass vClass,
            Color bodyColor,
            Shader litShader,
            Vector3[] loop,
            TrafficLightIntersection[] signals,
            float speedMps,
            int startWp)
        {
            GameObject root = new GameObject(goName);
            root.transform.SetParent(transform, false);

            Vector3 bodyScale;
            Vector3 cabinScale;
            Vector3 cabinOffset;

            switch (vClass)
            {
                case TrafficVehicleClass.LocalBoxVan:
                    bodyScale = new Vector3(2.25f, 2.35f, 6.2f);
                    cabinScale = new Vector3(2.15f, 1.35f, 1.7f);
                    cabinOffset = new Vector3(0f, 1.25f, 2.3f);
                    break;
                case TrafficVehicleClass.PickupTruck:
                    bodyScale = new Vector3(2.05f, 1.15f, 5.4f);
                    cabinScale = new Vector3(1.92f, 0.88f, 2.1f);
                    cabinOffset = new Vector3(0f, 1.48f, 0.4f);
                    break;
                case TrafficVehicleClass.CitySuv:
                    bodyScale = new Vector3(2.00f, 1.18f, 4.7f);
                    cabinScale = new Vector3(1.88f, 0.78f, 2.7f);
                    cabinOffset = new Vector3(0f, 1.48f, -0.2f);
                    break;
                case TrafficVehicleClass.CitySedan:
                default:
                    bodyScale = new Vector3(1.88f, 0.92f, 4.5f);
                    cabinScale = new Vector3(1.74f, 0.68f, 2.2f);
                    cabinOffset = new Vector3(0f, 1.24f, -0.15f);
                    break;
            }

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, bodyScale.y * 0.55f + 0.35f, 0f);
            col.size = new Vector3(bodyScale.x, bodyScale.y + 0.5f, bodyScale.z);

            Material bodyMat = new Material(litShader);
            if (bodyMat.HasProperty("_BaseColor")) bodyMat.SetColor("_BaseColor", bodyColor);
            if (bodyMat.HasProperty("_Color")) bodyMat.SetColor("_Color", bodyColor);
            if (bodyMat.HasProperty("_Smoothness")) bodyMat.SetFloat("_Smoothness", 0.78f);

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(chassis.GetComponent<Collider>());
            chassis.transform.SetParent(root.transform, false);
            chassis.transform.localPosition = new Vector3(0f, bodyScale.y * 0.5f + 0.35f, 0f);
            chassis.transform.localScale = bodyScale;
            chassis.GetComponent<Renderer>().sharedMaterial = bodyMat;

            GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(cabin.GetComponent<Collider>());
            cabin.transform.SetParent(root.transform, false);
            cabin.transform.localPosition = cabinOffset;
            cabin.transform.localScale = cabinScale;
            cabin.GetComponent<Renderer>().sharedMaterial = bodyMat;

            // Rear brake light bar
            GameObject brakeBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(brakeBar.GetComponent<Collider>());
            brakeBar.transform.SetParent(root.transform, false);
            brakeBar.transform.localPosition = new Vector3(0f, 0.95f, -bodyScale.z * 0.51f);
            brakeBar.transform.localScale = new Vector3(bodyScale.x * 0.82f, 0.22f, 0.08f);

            AiTrafficVehicle ai = root.AddComponent<AiTrafficVehicle>();
            ai.Initialize(vClass, loop, signals, speedMps, brakeBar.GetComponent<Renderer>(), startWp);
            return ai;
        }
    }
}
