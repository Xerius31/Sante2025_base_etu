using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using hapticDriver;
using UnityEditor;
using UnityEngine;
using Timer = System.Threading.Timer;


public class VibrationManager_minimal: MonoBehaviour
{
    [Serializable]
    public class SequenceItem
    {
        [NonReorderable] public int[] intensities = new int[4];

        [Range(0, 1000)]
        public int duration = 0;
    

        public byte[] getIntensities()
        {
            byte[] newIntensities = new byte[5];
            for (int i = 0; i < this.intensities.Length; i++)
            {
                newIntensities[i] = (byte)this.intensities[i];
            }
            newIntensities[4] = Driver.EndMarker;
            return newIntensities;
        }

    }


    public string devicePort = "COM6";
    private Timer callbackTimer;
    private Driver driver;
    
    
    // [Range(0,255)]
    // public int intensity = 0;
    public int period = 40;
    // public int duration = 200;


    // public List<bool> motors = new List<bool>(4); // The elements type must be Serializable
    public List<SequenceItem> sequence = new List<SequenceItem>();

    public bool useMock = false;

    public void InitDriver()
    {
        Disconnect();
        // create a new driver instance
        driver = new Driver(devicePort, useMock);
        // create a new timer that will call the emitterCallback function every 40ms
        callbackTimer = new Timer(EmitterCallback, null, 0, this.period);
    }

    public void Disconnect()
    {
        if (driver != null)
        {
            driver.Close();
            driver = null;
            callbackTimer.Dispose();
            callbackTimer = null;
        }
    }

    
    // the Start function is called when a script is enabled
    public void Start()
    {
        InitDriver();
    }
    
    // this function is called every 40ms
    private void EmitterCallback(object state)
    {
        //driver.SetMessage(getDefaultMessage());
        driver.SendMessage();
    }
    
    // default message is a message with all motors at 0 + the end marker
    private byte[] getDefaultMessage()
    {
        return new byte[5] { 0, 0, 0, 0, Driver.EndMarker };
    }
    
    // example of a function that will play a vibration on one motor
    // this function is asynchronous, meaning that it will not block the main thread
/*    public async void playOne()
    {
        byte[] intensities= new byte[5];
        for (int i = 0; i < motors.ToArray().Length; i++)
        {
            intensities[i] = motors[i] ? (byte)this.intensity : (byte)0;
        }

        intensities[4] = Driver.EndMarker;

        driver.SetMessage(intensities);
        await Task.Delay(duration);
        driver.SetMessage(getDefaultMessage());
    }
*/
    public async void playSequence()
    {
        foreach (var item in this.sequence)
        {
            driver.SetMessage(item.getIntensities());
            await Task.Delay(item.duration);
            driver.SetMessage(getDefaultMessage());
        }

    }
}


// this is the editor script that will be used to display buttons in the inspector
[CustomEditor(typeof(VibrationManager_minimal))]
public class VibrationManagerEditor : Editor
{
    // instance is the object that is being edited/displayed
    private VibrationManager_minimal instance;
    private void OnEnable()
    {
        instance = (VibrationManager_minimal)target;
    }

    // this function is called when the inspector is drawn
    // this is where we can add buttons
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI(); // draw the default inspector

        // Button example
        if (GUILayout.Button("This is a button")) {
            Debug.Log("Button pressed");
            // instance.playOne();
            instance.playSequence();
        };

        if (GUILayout.Button("Initialize Driver")) instance.InitDriver();
        if (GUILayout.Button("Disconnect")) instance.Disconnect();
    }
}