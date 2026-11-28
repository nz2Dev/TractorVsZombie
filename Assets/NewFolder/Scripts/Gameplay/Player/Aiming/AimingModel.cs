using System.Collections.Generic;

using UnityEngine;

public class AimingModel {
    public List<int> AutoControlledWeapons { get; } = new ();
    public List<int> ManuallyControlledWeapons { get; } = new ();
    public TopDownAimInput AimInput { get; set; }
    public bool FireInput { get; set; }
}
