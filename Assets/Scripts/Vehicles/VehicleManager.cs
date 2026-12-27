using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class VehicleManager
{
    private readonly List<VehicleController> vehicles = new List<VehicleController>();

    public IReadOnlyList<VehicleController> Vehicles => vehicles;

    public void RegisterVehicle(VehicleController vehicle)
    {
        if (vehicle != null && !vehicles.Contains(vehicle))
        {
            vehicles.Add(vehicle);
        }
    }

    public void UnregisterVehicle(VehicleController vehicle)
    {
        vehicles.Remove(vehicle);
    }

    public VehicleController GetNearestVehicle(Vector3 position, float maxDistance = float.MaxValue)
    {
        VehicleController nearest = null;
        float nearestDistance = maxDistance;
        foreach (VehicleController vehicle in vehicles)
        {
            if (vehicle == null)
            {
                continue;
            }

            float distance = Vector3.Distance(position, vehicle.transform.position);
            if (distance <= nearestDistance)
            {
                nearest = vehicle;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
}
