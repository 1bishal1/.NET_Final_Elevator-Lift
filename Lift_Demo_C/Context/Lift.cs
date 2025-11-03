using Lift_OOP_2337714.concreteClass;
using Lift_OOP_2337714.stateInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lift_OOP_2337714.Context
{
	internal class Lift
	{

		public ILiftState _CurrentState;

		public Button MainElevator;
		public int LiftSpeed;
		public int FormSize;
		public System.Windows.Forms.Timer LiftTimer;
		public System.Windows.Forms.Timer LiftTimerDown;

		// Door properties
		public Button LeftDoorBottom;
		public Button RightDoorBottom;
		public Button LeftDoorTop;
		public Button RightDoorTop;
		public System.Windows.Forms.Timer DoorTimer;
		public System.Windows.Forms.Timer DoorTimerTop;
		public int DoorSpeed;
		public int DoorOpenMaxWidth;
		public Form Form;

		public Lift(Button mainElevator, int liftSpeed, int formSize, System.Windows.Forms.Timer liftTimer, System.Windows.Forms.Timer liftTimerDown)
		{
			MainElevator = mainElevator;
			LiftSpeed = liftSpeed;
			FormSize = formSize;
			LiftTimer = liftTimer;
			_CurrentState = new DoorClosedState(); // Start with doors closed (ready state)
			LiftTimerDown = liftTimerDown;
		}

		public void SetDoorProperties(Button leftDoorBottom, Button rightDoorBottom, Button leftDoorTop, Button rightDoorTop, 
			System.Windows.Forms.Timer doorTimer, System.Windows.Forms.Timer doorTimerTop, int doorSpeed, int doorOpenMaxWidth, Form form)
		{
			LeftDoorBottom = leftDoorBottom;
			RightDoorBottom = rightDoorBottom;
			LeftDoorTop = leftDoorTop;
			RightDoorTop = rightDoorTop;
			DoorTimer = doorTimer;
			DoorTimerTop = doorTimerTop;
			DoorSpeed = doorSpeed;
			DoorOpenMaxWidth = doorOpenMaxWidth;
			Form = form;
		}

		public void SetState(ILiftState state)
		{
			_CurrentState = state;
		}

		public void MovingUp()
		{
			_CurrentState.MovingUp(this);
		}

		public void MovingDown()
		{
			_CurrentState.MovingDown(this);
		}

		public void OpenDoor()
		{
			_CurrentState.OpenDoor(this);
		}

		public void CloseDoor()
		{
			_CurrentState.CloseDoor(this);
		}

		public bool IsAtTop()
		{
			return MainElevator.Top <= 50; // Near top of form
		}

		public bool IsAtBottom()
		{
			return MainElevator.Bottom >= FormSize - 50; // Near bottom of form
		}
	}
}
