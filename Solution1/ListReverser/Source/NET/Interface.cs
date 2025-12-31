using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssListReverser {

	public interface IssListReverser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssInputText"></param>
		/// <param name="ssOutputResult"></param>
		void MssReverser(RLOutputStructureRecordList ssInputText, out RLOutputStructureRecordList ssOutputResult);

	} // IssListReverser

} // OutSystems.NssListReverser
