using System;
using System.Data;
using System.Collections;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;
using OutSystems.HubEdition.RuntimePlatform.NewRuntime;

namespace OutSystems.NssRandomNumberGuess {

	/// <summary>
	/// RecordList type <code>RLGuessResultRecordList</code> that represents a record list of
	///  <code>GuessResult</code>
	/// </summary>
	[Serializable()]
	public partial class RLGuessResultRecordList: GenericRecordList<RCGuessResultRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCGuessResultRecord GetElementDefaultValue() {
			return new RCGuessResultRecord("");
		}

		public T[] ToArray<T>(Func<RCGuessResultRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLGuessResultRecordList recordlist, Func<RCGuessResultRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLGuessResultRecordList(RCGuessResultRecord[] array) {
			RLGuessResultRecordList result = new RLGuessResultRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLGuessResultRecordList ToList<T>(T[] array, Func <T, RCGuessResultRecord> converter) {
			RLGuessResultRecordList result = new RLGuessResultRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLGuessResultRecordList FromRestList<T>(RestList<T> restList, Func <T, RCGuessResultRecord> converter) {
			RLGuessResultRecordList result = new RLGuessResultRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLGuessResultRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLGuessResultRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLGuessResultRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLGuessResultRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
		}

		public override BitArray[] GetDefaultOptimizedValues() {
			BitArray[] def = new BitArray[1];
			def[0] = null;
			return def;
		}
		/// <summary>
		/// Create as new list
		/// </summary>
		/// <returns>The new record list</returns>
		protected override OSList<RCGuessResultRecord> NewList() {
			return new RLGuessResultRecordList();
		}


	} // RLGuessResultRecordList
}
