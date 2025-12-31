using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssRock_Paper_Scissors {

	public class CssRock_Paper_Scissors: IssRock_Paper_Scissors {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssUserChoice_"></param>
		/// <param name="ssComputerChoice_"></param>
		/// <param name="ssResult_"></param>
		public void MssPlayRSP(string ssUserChoice_, out string ssComputerChoice_, out string ssResult_) {
			String[] choices = { "rock", "paper", "scissors" };
			Random rnd = new Random();
			ssComputerChoice_ = choices[rnd.Next(0, 3)];

			ssUserChoice_ = ssUserChoice_.ToLower();

			if (ssUserChoice_ == ssComputerChoice_)
			{
				ssResult_ = "Draw!";
			} else if (
				(ssUserChoice_ == "rock" && ssComputerChoice_ == "scissors") ||
				(ssUserChoice_ == "paper" && ssComputerChoice_ == "rock") ||
				(ssUserChoice_ == "scissors" && ssComputerChoice_ == "paper")
                )
				{
				ssResult_ = "You Win!";
			} else
			{ ssResult_ = "Computer Wins!"; }
			
			// TODO: Write implementation for action
		} // MssPlayRSP

	} // CssRock_Paper_Scissors

} // OutSystems.NssRock_Paper_Scissors

