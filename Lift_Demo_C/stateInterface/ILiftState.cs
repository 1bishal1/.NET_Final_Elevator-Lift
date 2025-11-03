using Lift_OOP_2337714.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lift_OOP_2337714.stateInterface
{
	internal interface ILiftState
	{
		void MovingUp(Lift lift);
		void MovingDown(Lift lift);
		void OpenDoor(Lift lift);
		void CloseDoor(Lift lift);
	}
}
