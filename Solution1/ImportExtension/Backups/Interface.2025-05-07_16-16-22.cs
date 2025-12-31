using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssImportExtension {

	public interface IssImportExtension {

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
		void MssCssImportExtensionAdd(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32);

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
		void MssCssImportExtensionSub(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32);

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
		void MssCssImportExtensionMulti(object ssThis_CssImportExtension, int ssx, int ssy, out int ssReturn_Int32);

	} // IssImportExtension

} // OutSystems.NssImportExtension
