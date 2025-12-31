using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssExtensionReverse {

	public class CssExtensionReverse: IssExtensionReverse {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputString"></param>
		/// <param name="ssreverseString"></param>
		public void MssReverseString(string ssinputString, out string ssreverseString) {
			char[] inputString = ssinputString.ToCharArray();
			Array.Reverse(inputString);
			ssreverseString = new string(inputString);
			// TODO: Write implementation for action
		} // MssReverseString

	} // CssExtensionReverse

} // OutSystems.NssExtensionReverse

