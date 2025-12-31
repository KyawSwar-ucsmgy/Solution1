using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssCSVParser {

	public interface IssCSVParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssCsvText_"></param>
		/// <param name="ssParsedPersons_"></param>
		void MssParseCSV(string ssCsvText_, out RLPersonRecordList ssParsedPersons_);

	} // IssCSVParser

} // OutSystems.NssCSVParser
