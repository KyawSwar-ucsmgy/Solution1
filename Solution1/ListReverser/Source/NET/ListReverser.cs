using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssListReverser {

	public class CssListReverser: IssListReverser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssInputText"></param>
		/// <param name="ssOutputResult"></param>
		public void MssReverser(RLOutputStructureRecordList ssInputText, out RLOutputStructureRecordList ssOutputResult) {
			ssOutputResult = new RLOutputStructureRecordList();
			for (int i = ssInputText.Count - 1; i >= 0; i--)
			{
				ssOutputResult.Add(ssInputText[i]);
			}
			// TODO: Write implementation for action
		} // MssReverser

	} // CssListReverser

} // OutSystems.NssListReverser

