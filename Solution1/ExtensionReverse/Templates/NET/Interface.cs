using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssExtensionReverse {

	public interface IssExtensionReverse {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputString"></param>
		/// <param name="ssreverseString"></param>
		void MssReverseString(string ssinputString, out string ssreverseString);

	} // IssExtensionReverse

} // OutSystems.NssExtensionReverse
