using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssSettingsParser {

	public class CssSettingsParser: IssSettingsParser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssSettingsText"></param>
		/// <param name="ssSettings"></param>
		public void MssSettings_Read(string ssSettingsText, out RLSettingRecordList ssSettings) {
			ssSettings = new RLSettingRecordList();
			// TODO: Write implementation for action
		} // MssSettings_Read

	} // CssSettingsParser

} // OutSystems.NssSettingsParser

