//______________________________________________
// ALIyerEdon
// https://assetstore.unity.com/publishers/23606
//______________________________________________

using UnityEngine;
using System.Collections;
using ALIyerEdon;

namespace ALIyerEdon
{
	public class InputSystem : MonoBehaviour
	{

		[HideInInspector] public bool canControl = false;

		[Tooltip("Automatically switch between keyboard and mobile controls based on the running platform")]
		public bool autoSwitchPlatform = true;
		// Select control type => Touch or keyboard
		[Tooltip("Keyboard for pc and mobile for touch platforms")]
		public InputType controlType;


		EasyCarController controller;


		float motorInput, steerInput;
		bool touchGas, touchBrake;
		bool handBrake;

		[Header("Components")]
		ALIyerEdon.Joystick vJoystick;
		bool sWheelControl;

		public GameObject joystick;
		public GameObject arrowKeys;

		// Accelerometer controlling
		[Header("Accelerometer")]
		public float accelSensibility = 10f;
		public float accelSmooth = 0.5f;
		Vector3 curAc;
		bool accelInput;

		[Header("Keyboard Keys")]
		public KeyCode CameraSwitch = KeyCode.C;
		public KeyCode HandBrake = KeyCode.Space;
		public KeyCode Nitro = KeyCode.LeftShift;
		public KeyCode Pause = KeyCode.Escape;

		IEnumerator Start()
		{
			if (PlayerPrefs.GetFloat("accelSensibility") == 0)
				PlayerPrefs.SetFloat("accelSensibility", 10f);


			vJoystick = joystick != null ? joystick.GetComponent<ALIyerEdon.Joystick>() : null;

			if (autoSwitchPlatform)
			{
#if UNITY_EDITOR || UNITY_WEBGL || UNITY_STANDALONE || UNITY_WSA
				controlType = InputType.Keyboard;
#else
						controlType = InputType.Mobile;			
#endif
			}

			if (PlayerPrefs.GetInt("ControlType") == 0)
			{
				joystick.SetActive(false);
				arrowKeys.SetActive(true);
			}
			if (PlayerPrefs.GetInt("ControlType") == 1)
			{
				joystick.SetActive(true);
				arrowKeys.SetActive(false);
				sWheelControl = true;
			}
			if (PlayerPrefs.GetInt("ControlType") == 2)
			{
				joystick.SetActive(false);
				arrowKeys.SetActive(false);
				accelInput = true;
			}



			accelSensibility = PlayerPrefs.GetFloat("accelSensibility");

			yield return new WaitForEndOfFrame();

			controller = GameObject.FindGameObjectWithTag("Player")
				.GetComponent<EasyCarController>();

			GameObject.FindGameObjectWithTag("Player")
				.GetComponent<Car_AI>().enabled = false;
		}

		void Update()
		{

			if (!controller || !canControl)
				return;

			if (controlType == InputType.Mobile && accelInput)
			{
				// Controll steering (mobile)	
				// 		
				if (Input.acceleration.x > 0.2f || Input.acceleration.x < -0.2f)
				{
					steerInput = Mathf.Lerp(steerInput,
						Mathf.Clamp(Input.acceleration.x * accelSensibility * 0.4f, -1f, 1f),
						1f - Mathf.Exp(-Time.unscaledDeltaTime / Mathf.Max(0.01f, accelSmooth)));
				}
				else
				{
					steerInput = 0;
				}

			}

			if (controlType == InputType.Mobile && sWheelControl && vJoystick != null)
				steerInput = Mathf.Clamp(vJoystick.GetHorizontal(0) * 0.38333f, -1f, 1f);


			if (controlType == InputType.Keyboard)
			{

				motorInput = Input.GetAxis("Vertical");

				steerInput = Input.GetAxis("Horizontal");

				if (Input.GetKey(HandBrake))
					handBrake = true;
				else
					handBrake = false;


				if (Input.GetKeyDown(CameraSwitch))
					FindObjectOfType<CameraSwitch>().NextCamera();

				if (Input.GetKeyDown(Pause))
					FindObjectOfType<Pause_Menu>().Pause();
			}

			if (controlType == InputType.Mobile)
				motorInput = touchBrake ? -1f : touchGas ? 1f : 0f;

			controller.Move(motorInput, steerInput, handBrake);

		}

		public void Throttle()
		{
			if (controlType == InputType.Mobile)
				touchGas = true;
		}

		public void ThrottleRelease()
		{
			if (controlType == InputType.Mobile)
				touchGas = false;
		}

		public void Steer(bool state)
		{
			if (controlType == InputType.Mobile)
			{
				if (state)
					steerInput = 1f;
				else
					steerInput = -1f;
			}
		}

		public void SteerRelease()
		{
			if (controlType == InputType.Mobile)
				steerInput = 0;

		}

		public void Brake(bool state)
		{
			if (controlType == InputType.Mobile)
			{
				touchBrake = state;
			}
		}

		public void Hand_Brake(bool state)
		{
			handBrake = state;
		}

		void OnApplicationFocus(bool focused)
		{
			if (!focused) ResetTouchInput();
		}

		void OnApplicationPause(bool paused)
		{
			if (paused) ResetTouchInput();
		}

		void OnDisable() => ResetTouchInput();

		void ResetTouchInput()
		{
			if (controlType != InputType.Mobile) return;
			touchGas = touchBrake = handBrake = false;
			motorInput = steerInput = 0f;
			if (controller != null) controller.Move(0f, 0f, false);
		}

		public void LoadLevel(string name)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(name);
		}

		public void Pause_Game()
		{
			FindObjectOfType<Pause_Menu>().Pause();
		}

		public void Switch_Camera()
		{
			FindObjectOfType<CameraSwitch>().NextCamera();
		}
	}
}
