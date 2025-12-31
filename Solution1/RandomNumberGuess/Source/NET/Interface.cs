using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssRandomNumberGuess {

	public interface IssRandomNumberGuess {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssTargetNumber"></param>
		/// <param name="ssUserGuess"></param>
		/// <param name="ssResult"></param>
		void MssCheckGuess(int ssTargetNumber, int ssUserGuess, out RCGuessResultRecord ssResult);

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssMin"></param>
		/// <param name="ssMax"></param>
		/// <param name="ssRandomNumber"></param>
		void MssGenerateTargetNumber(int ssMin, int ssMax, out int ssRandomNumber);

	} // IssRandomNumberGuess

} // OutSystems.NssRandomNumberGuess
