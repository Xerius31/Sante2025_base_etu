
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using hapticDriver;
using UnityEngine;

public class VibrationManager
{
    public string devicePort = "COM6";

    private Timer callbackTimer;
    private Driver driver;

    public int delay;
    public int duration;

    private bool used = false;

    public List<bool> motors = new(4);

    public bool useMock = true;

    public VibrationManager(bool useMock, int duration = 200, int delay = 40)
    {
        this.useMock = useMock;
        this.duration = duration;
        this.delay = delay;
    }

    /* --- Initialization --- */

    public void InitDriver()
    {
        Debug.Log("[VibrationManager] Init Driver (mock: " + useMock + ")");
        Disconnect();
        driver = new Driver(devicePort, useMock);
        callbackTimer = new Timer(EmitterCallback, null, 0, delay);
    }

    public void Disconnect()
    {
        Debug.Log("[VibrationManager] Disconnect Driver");

        callbackTimer?.Dispose();
        callbackTimer = null;

        if (driver != null)
        {
            driver.Close();
            driver = null;
        }
    }

    /* --- Driver callback --- */

    private void EmitterCallback(object state)
    {
        driver?.SendMessage();
    }

    /* --- Default message --- */

    private byte[] getDefaultMessage()
    {
        return new byte[5] { 0, 0, 0, 0, Driver.EndMarker };
    }

    /* --- Message creation --- */

    private byte[] CreateMessage(int[] ints)
    {
        byte[] intensities = new byte[5];

        for (int i = 0; i < 4; i++)
        {
            intensities[i] = (byte)ints[i];
        }

        intensities[4] = Driver.EndMarker;

        return intensities;
    }

    /* --- Single vibration --- */

    public async Task playOne(int[] ints)
    {
        if (used)
            return;

        if (driver == null)
            throw new InvalidOperationException("Driver not initialized.");

        used = true;

        Debug.Log("[VibrationManager] PlayOne");

        try
        {
            byte[] intensities = CreateMessage(ints);

            driver.SetMessage(intensities);

            // Vibration duration.
            await Task.Delay(2 * duration / 3);

            // Stop vibration.
            driver.SetMessage(getDefaultMessage());

            // Cooldown.
            await Task.Delay(duration * 3);
        }
        finally
        {
            driver?.SetMessage(getDefaultMessage());
            used = false;
            Debug.Log("[VibrationManager] PlayOne finished");
        }
    }

    /* --- Continuous vibration --- */

    public async Task playContinue(int[] ints)
    {
        if (used)
            return;

        if (driver == null)
            throw new InvalidOperationException("Driver not initialized.");

        used = true;
        Debug.Log("[VibrationManager] PlayContinue");
        try
        {
            byte[] intensities = CreateMessage(ints);

            driver.SetMessage(intensities);

            // Continuous vibration duration.
            await Task.Delay(duration * 3);

            if (driver == null)
            {
                return;
            }
            // Stop vibration.
            driver.SetMessage(getDefaultMessage());

            // Cooldown.
            await Task.Delay(duration / 2);
        }
        finally
        {
            driver?.SetMessage(getDefaultMessage());
            used = false;
            Debug.Log("[VibrationManager] PlayContinue finished");
        }
    }
}
