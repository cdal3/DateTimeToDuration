#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
#endregion

public class ReportObjectLogic : BaseNetLogic
{
    public override void Start()
    {
        CalculateDuration();
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }

    [ExportMethod]
    public void CalculateDuration()
    {
        var startTime = Owner.GetVariable("StartTime");
        var endTime = Owner.GetVariable("EndTime");
        var duration = Owner.GetVariable("Duration");

        DateTime start = (DateTime)startTime.Value;
        DateTime end = (DateTime)endTime.Value;

        TimeSpan timeSpan = end - start;
        duration.Value = timeSpan.TotalMilliseconds;

    }
}
