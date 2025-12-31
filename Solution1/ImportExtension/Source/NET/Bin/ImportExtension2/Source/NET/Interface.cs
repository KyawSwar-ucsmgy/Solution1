using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssImportExtension2 {

	public interface IssImportExtension2 {

		/// <summary>
		/// Import Details:
		/// 
		///  - Action CssImportExtension2Add:
		///         Target: Method Add(int, int): int
		///         Declaring Type: OutSystems.NssImportExtension2.CssImportExtension2
		///         Parameters:
		///             x(Integer &lt;- int)
		///             y(Integer &lt;- int)
		///             Return_Int32(Integer &lt;- int): Parameter added to hold the method return
		/// </summary>
		/// <param name="ssx"></param>
		/// <param name="ssy"></param>
		/// <param name="ssReturn_Int32"></param>
		void MssCssImportExtension2Add(int ssx, int ssy, out int ssReturn_Int32);

	} // IssImportExtension2

} // OutSystems.NssImportExtension2
