
/**
 * Copyright (c) 2017 The Campfire Union Inc - All Rights Reserved.
 *
 * Licensed under the MIT license. See LICENSE file in the project root for
 * full license information.
 *
 * Email:   info@campfireunion.com
 * Website: https://www.campfireunion.com
 */

using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

namespace VRKeys
{
    /// <summary>
    /// Base class for platform-specific inputs and controller access.
    /// </summary>
    public class Controller : MonoBehaviour
    {
        private Mallet mallet;

        private InputDeviceCharacteristics characteristics =
            InputDeviceCharacteristics.None;

        private InputDevice _device = new InputDevice();

        private void Start()
        {
            mallet = GetComponent<Mallet>();

            if (mallet == null)
            {
                Debug.LogError(
                    "VRKeys Controller: Mallet component not found.",
                    this
                );
                return;
            }

            characteristics =
                InputDeviceCharacteristics.HeldInHand |
                InputDeviceCharacteristics.Controller |
                (mallet.hand == Mallet.MalletHand.Left
                    ? InputDeviceCharacteristics.Left
                    : InputDeviceCharacteristics.Right);
        }

        private InputDevice GetDevice()
        {
            if (_device.isValid)
            {
                return _device;
            }

            if (characteristics == InputDeviceCharacteristics.None)
            {
                return _device;
            }

            List<InputDevice> devices = new List<InputDevice>();

            InputDevices.GetDevicesWithCharacteristics(
                characteristics,
                devices
            );

            foreach (InputDevice device in devices)
            {
                if (device.isValid)
                {
                    _device = device;
                    break;
                }
            }

            return _device;
        }

        private bool DeviceIsValid()
        {
            return GetDevice().isValid;
        }

        public void TriggerPulse()
        {
            InputDevice device = GetDevice();

            if (!device.isValid)
            {
                return;
            }

            device.SendHapticImpulse(
                0,
                0.3f,
                0.05f
            );
        }

        public bool OnGrip()
        {
            InputDevice device = GetDevice();

            if (!device.isValid)
            {
                return false;
            }

            if (device.TryGetFeatureValue(
                CommonUsages.gripButton,
                out bool value))
            {
                return value;
            }

            return false;
        }
    }
}
