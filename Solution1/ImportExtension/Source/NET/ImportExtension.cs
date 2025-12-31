using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssImportExtension {

	public class CssImportExtension: IssImportExtension {

		/// <summary>
		/// Import Details:
		/// 
		///  - Action CssImportExtensionAdd:
		///         Target: Method Add(int, int): int
		///         Declaring Type: OutSystems.NssImportExtension.CssImportExtension
		///         Parameters:
		///             This_CssImportExtension(Object &lt;- OutSystems.NssImportExtension.CssImportExtension): Parameter added to hold the object instance to invoke
		///             x(Integer &lt;- int)
		///             y(Integer &lt;- int)
		///             Return_Int32(Integer &lt;- int): Parameter added to hold the method return
		/// </summary>
		/// <param name="ssThis_CssImportExtension"></param>
		/// <param name="ssx"></param>
		/// <param name="ssy"></param>
		/// <param name="ssReturn_Int32"></param>
		public void MssCssImportExtensionAdd(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32) {
			ssReturn_Int32 = 0;
			// Implementation for action
			ssReturn_Int32 = ((OutSystems.NssImportExtension.CssImportExtension) ssThis_CssImportExtension).Add(ssx, ssy);
		} // MssCssImportExtensionAdd

		/// <summary>
		/// Import Details:
		/// 
		///  - Action CssImportExtensionSub:
		///         Target: Method Sub(int, int): int
		///         Declaring Type: OutSystems.NssImportExtension.CssImportExtension
		///         Parameters:
		///             This_CssImportExtension(Object &lt;- OutSystems.NssImportExtension.CssImportExtension): Parameter added to hold the object instance to invoke
		///             x(Integer &lt;- int)
		///             y(Integer &lt;- int)
		///             Return_Int32(Integer &lt;- int): Parameter added to hold the method return
		/// </summary>
		/// <param name="ssThis_CssImportExtension"></param>
		/// <param name="ssx"></param>
		/// <param name="ssy"></param>
		/// <param name="ssReturn_Int32"></param>
		public void MssCssImportExtensionSub(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32) {
			ssReturn_Int32 = 0;
			// Implementation for action
			ssReturn_Int32 = ((OutSystems.NssImportExtension.CssImportExtension) ssThis_CssImportExtension).Sub(ssx, ssy);
		} // MssCssImportExtensionSub

		/// <summary>
		/// Import Details:
		/// 
		///  - Action CssImportExtensionMulti:
		///         Target: Method Multi(int, int): int
		///         Declaring Type: OutSystems.NssImportExtension.CssImportExtension
		///         Parameters:
		///             This_CssImportExtension(Object &lt;- OutSystems.NssImportExtension.CssImportExtension): Parameter added to hold the object instance to invoke
		///             x(Integer &lt;- int)
		///             y(Integer &lt;- int)
		///             Return_Int32(Integer &lt;- int): Parameter added to hold the method return
		/// </summary>
		/// <param name="ssThis_CssImportExtension"></param>
		/// <param name="ssx"></param>
		/// <param name="ssy"></param>
		/// <param name="ssReturn_Int32"></param>
		public void MssCssImportExtensionMulti(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32) {
			ssReturn_Int32 = 0;
			// Implementation for action
			ssReturn_Int32 = ((OutSystems.NssImportExtension.CssImportExtension) ssThis_CssImportExtension).Multi(ssx, ssy);
		} // MssCssImportExtensionMulti
		public int Add(int x, int y)
		{
			return x + y;
		}
        public int Sub(int x, int y)
        {
            return x - y;
        }
        public int Multi(int x, int y)
        {
            return x * y;
        }
    } // CssImportExtension

} // OutSystems.NssImportExtension

