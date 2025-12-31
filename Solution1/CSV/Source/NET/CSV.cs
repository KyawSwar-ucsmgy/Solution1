using System;
using System.Collections;
using System.Data;
using System.Text;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssCSV {

	public class CssCSV: IssCSV {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputFile"></param>
		/// <param name="ssCSVData"></param>
		public void MssCSVData1(byte[] ssinputFile, out RLCSVDataRecordList ssCSVData) {

			string csvText = Encoding.UTF8.GetString(ssinputFile);

			var lines = csvText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

			ssCSVData = new RLCSVDataRecordList();

			if(lines.Length < 2)
			{
				throw new Exception("CSV data is empty or incorrectly formatted");

			}
			var headers = lines[0].Split(',');

			for(int i = 1; i < lines.Length; i++)
			{
				var values = lines[i].Split(',');
				RLCSVDataRecordList recordList = new RLCSVDataRecordList();
				recordList.Add(values);
				ssCSVData.Add(recordList);
			}

			//ssCSVData = "";
			// TODO: Write implementation for action
		} // MssCSVData1


		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssinputFile"></param>
		public void MssAction1(byte[] ssinputFile) {
			// TODO: Write implementation for action
		} // MssAction1


	} // CssCSV

} // OutSystems.NssCSV

