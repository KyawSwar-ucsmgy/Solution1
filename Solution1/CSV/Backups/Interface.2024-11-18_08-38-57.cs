using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssCSV {

	public interface IssCSV {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputFile"></param>
		/// <param name="ssCSVData"></param>
		void MssCSVData1(byte[] ssinputFile, out RLCSVDataRecordList ssCSVData);

	} // IssCSV

} // OutSystems.NssCSV
