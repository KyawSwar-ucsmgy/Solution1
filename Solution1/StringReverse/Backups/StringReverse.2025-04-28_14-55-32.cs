using System;
using System.Collections;
using System.Data;
using System.Linq;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssStringReverse {

	public class CssStringReverse: IssStringReverse {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputString"></param>
		/// <param name="ssreverseString"></param>
		//public void MssStringReverse(string ssinputString, out string ssreverseString) {
		//	ssreverseString = "";
		//	// TODO: Write implementation for action
		//} // MssStringReverse


		/// <summary>
		/// 
		/// </summary>
		public string MssStringReverse(string ssinputString, out string ssreverseString) {
			char[] chars = ssinputString.ToCharArray();
			Array.Reverse(chars);
            return ssreverseString = new string(chars);
            
			// TODO: Write implementation for action
		} // MssStringReverse


	} // CssStringReverse

} // OutSystems.NssStringReverse

