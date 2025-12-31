using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssSettingsParser {

	public interface IssSettingsParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssSettingsText"></param>
		/// <param name="ssSettings"></param>
		void MssSettings_Read(string ssSettingsText, out RLSettingRecordList ssSettings);

	} // IssSettingsParser

} // OutSystems.NssSettingsParser
