using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using hapticDriver;
using UnityEditor;
using UnityEngine;
using Timer = System.Threading.Timer;


public class VibrationManager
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


    public int intensity;
    public int delay;
    public int duration;
    bool used = false;

    public List<bool> motors = new(4); // The elements type must be Serializable

    /*    public List<SequenceItem> sequence = new List<SequenceItem>();*/

    public bool useMock = true;

    /// <summary>
    /// init vibration manager
    /// </summary>
    /// <param name="useMock"></param>
    /// <param name="intensity">la force de vibration</param>
    /// <param name="delay">le delay entre les intra-vibration</param>
    /// <param name="duration">la durée de la vibration</param>
    public VibrationManager(bool useMock, int intensity = 100, int delay = 40, int duration = 200)
    {
        this.useMock = useMock;
        this.intensity = intensity;
        this.delay = delay;
        this.duration = duration;
    }

    public void InitDriver()
    {
        Debug.Log("[VibrationManager] Init Driver (mock: " + useMock + ")");
        Disconnect();
        // create a new driver instance
        driver = new Driver(devicePort, useMock);
        // create a new timer that will call the emitterCallback function every 40ms
        callbackTimer = new Timer(EmitterCallback, null, 0, this.delay);
    }


    public void Disconnect()
    {
        Debug.Log("[VibrationManager] Disconnect Driver");
        if (driver != null)
        {
            driver.Close();
            driver = null;
            callbackTimer.Dispose();
            callbackTimer = null;
        }
    }


    // this function is called every 40ms
    private void EmitterCallback(object state)
    {
        // driver.SetMessage(getDefaultMessage());
        driver.SendMessage();
    }

    // default message is a message with all motors at 0 + the end marker
    private byte[] getDefaultMessage()
    {
        return new byte[5] { 0, 0, 0, 0, Driver.EndMarker };
    }

    // example of a function that will play a vibration on one motor
    // this function is asynchronous, meaning that it will not block the main thread
    public async void playOne(int[] ints)
    {
        if (used)
            return;
        used = true;
        Debug.Log("[VibrationManager] PlayOne");
        byte[] intensities = new byte[5];
        for (int i = 0; i < 4; i++)
        {
            intensities[i] = (byte)ints[i];
        }

        intensities[4] = Driver.EndMarker;

        driver.SetMessage(intensities);
        await Task.Delay(duration);
        driver.SetMessage(getDefaultMessage());
        await Task.Delay(duration);
        used = false;
    }
    /*
        public async void playSequence()
        {
            foreach (var item in this.sequence)
            {
                driver.SetMessage(item.getIntensities());
                await Task.Delay(item.duration);
                driver.SetMessage(getDefaultMessage());
            }

        }*/
}