using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssImportExtension2 {

	public class CssImportExtension2: IssImportExtension2 {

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
		public void MssCssImportExtension2Add(int ssx, int ssy, out int ssReturn_Int32) {
			ssReturn_Int32 = 0;
			// Implementation for action
			ssReturn_Int32 = OutSystems.NssImportExtension2.CssImportExtension2.Add(ssx, ssy);
		} // MssCssImportExtension2Add
		public static int Add(int x, int y)
		{
			return x + y;
		}
	} // CssImportExtension2

} // OutSystems.NssImportExtension2

