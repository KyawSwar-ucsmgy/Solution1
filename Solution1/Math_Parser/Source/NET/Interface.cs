using System;
using System.Collections;
using System.Data;
using OutSystems.HubEdition.RuntimePlatform;

namespace OutSystems.NssMath_Parser {

	public interface IssMath_Parser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssExpression"></param>
		/// <param name="ssArguments"></param>
		/// <param name="ssResults"></param>
		void MssExpression_Calculate(string ssExpression, RLArgumentRecordList ssArguments, out decimal ssResults);

	} // IssMath_Parser

} // OutSystems.NssMath_Parser
