using Lift_OOP_2337714.stateInterface;
using Lift_OOP_2337714.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lift_OOP_2337714.concreteClass
{
	internal class DoorOpenState : ILiftState
	{
		public void MovingUp(Lift lift)
		{
			// Cannot move while doors are open - close doors first
			lift.SetState(new DoorClosingState());
		}

		public void MovingDown(Lift lift)
		{
			// Cannot move while doors are open - close doors first
			lift.SetState(new DoorClosingState());
		}

		public void OpenDoor(Lift lift)
		{
			// Already open, do nothing
		}

		public void CloseDoor(Lift lift)
		{
			// Change to closing state
			lift.SetState(new DoorClosingState());
		}
	}
}

