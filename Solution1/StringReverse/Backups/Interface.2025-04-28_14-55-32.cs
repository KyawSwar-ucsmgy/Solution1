using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssStringReverse {

	public interface IssStringReverse {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputString"></param>
		/// <param name="ssreverseString"></param>
		void MssStringReverse(string ssinputString, out string ssreverseString);

	} // IssStringReverse

} // OutSystems.NssStringReverse
