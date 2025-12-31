using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssCSVParser {

	public class CssCSVParser: IssCSVParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssCsvText_"></param>
		/// <param name="ssParsedPersons_"></param>
		public void MssParseCSV(string ssCsvText_, out RLPersonRecordList ssParsedPersons_) {
			ssParsedPersons_ = new RLPersonRecordList();
			// TODO: Write implementation for action
		} // MssParseCSV

	} // CssCSVParser

} // OutSystems.NssCSVParser

