using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using org.mariuszgromada.math.mxparser;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.RuntimePublic.Db;

namespace OutSystems.NssMath_Parser {

	public class CssMath_Parser: IssMath_Parser {

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ssExpression"></param>
		/// <param name="ssArguments"></param>
		/// <param name="ssResults"></param>
		public void MssExpression_Calculate(string ssExpression, RLArgumentRecordList ssArguments, out decimal ssResults) {
	
			// TODO: Write implementation for action
			// Create a list of MathParser arguments, to load our arguments
			List<Argument> mathParseArgs = new List<Argument>();

            // Move arguments rec. list to beginning and prepare for iteration
			ssArguments.Reset();
			ssArguments.StartIteration();

			// While we don't reach the end of the record list...
			while (!ssArguments.Eof) {
				// Create a MathParser argument, with our argument attributes
				Argument mathParseArg = new Argument(
					ssArguments.CurrentRec.ssSTArgument.ssVariable,
					ssArguments.CurrentRec.ssSTArgument.ssValue);
                // Append the MathParser argument to the MathParser arg. list
				mathParseArgs.Add(mathParseArg);
                // Move record list's "Current" to next element
                ssArguments.Advance();
            }
            // Stop iterating over the record list
            ssArguments.EndIteration();
            // Create a MathParser expression with the needed information
			var exp = new Expression(ssExpression, mathParseArgs.ToArray());
			// Compute result of the expression for provided arguments
			double result = exp.calculate();
            // In case of error, throw an exceptio
			if (!exp.getSyntaxStatus())
			{
				throw new Exception(exp.getErrorMessage());
			}
			// Return result in output parameter
			ssResults = (decimal)result;
        } // MssExpression_Calculate
          // Stop iterating over the record list



    } // CssMath_Parser

} // OutSystems.NssMath_Parser

