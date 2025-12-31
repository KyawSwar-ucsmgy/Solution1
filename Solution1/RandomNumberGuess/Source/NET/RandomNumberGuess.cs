using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssRandomNumberGuess {

	public class CssRandomNumberGuess: IssRandomNumberGuess {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssMin"></param>
		/// <param name="ssMax"></param>
		/// <param name="ssRandomNumber"></param>
		public void MssGenerateTargetNumber(int ssMin, int ssMax, out int ssRandomNumber) {
			Random random = new Random();
			ssRandomNumber = random.Next(ssMin, ssMax + 1); // Inclusive of Max
                                                            // TODO: Write implementation for action
        } // MssGenerateTargetNumber

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssTargetNumber"></param>
		/// <param name="ssUserGuess"></param>
		/// <param name="ssResult"></param>
		public void MssCheckGuess(int ssTargetNumber, int ssUserGuess, out RCGuessResultRecord ssResult) {
			ssResult = new RCGuessResultRecord(null);

			if (ssUserGuess > ssTargetNumber)
			{
				ssResult.ssSTGuessResult.ssMessage = "Too High";
				ssResult.ssSTGuessResult.ssIsCorrect = false;
			} else if (ssUserGuess < ssTargetNumber)
				{
				ssResult.ssSTGuessResult.ssMessage = "Too Low";
				ssResult.ssSTGuessResult.ssIsCorrect = false;
			}
			else
			{
				ssResult.ssSTGuessResult.ssMessage = "Correct!";
				ssResult.ssSTGuessResult.ssIsCorrect = true;
			}
			// TODO: Write implementation for action
		} // MssCheckGuess

	} // CssRandomNumberGuess

} // OutSystems.NssRandomNumberGuess

