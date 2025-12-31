using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssRock_Paper_Scissors {

	public interface IssRock_Paper_Scissors {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssUserChoice_"></param>
		/// <param name="ssComputerChoice_"></param>
		/// <param name="ssResult_"></param>
		void MssPlayRSP(string ssUserChoice_, out string ssComputerChoice_, out string ssResult_);

	} // IssRock_Paper_Scissors

} // OutSystems.NssRock_Paper_Scissors
