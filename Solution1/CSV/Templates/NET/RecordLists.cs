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

namespace OutSystems.NssCSV {

	/// <summary>
	/// RecordList type <code>RLCSVDataRecordList</code> that represents a record list of
	///  <code>CSVData</code>
	/// </summary>
	[Serializable()]
	public partial class RLCSVDataRecordList: GenericRecordList<RCCSVDataRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCCSVDataRecord GetElementDefaultValue() {
			return new RCCSVDataRecord("");
		}

		public T[] ToArray<T>(Func<RCCSVDataRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLCSVDataRecordList recordlist, Func<RCCSVDataRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLCSVDataRecordList(RCCSVDataRecord[] array) {
			RLCSVDataRecordList result = new RLCSVDataRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLCSVDataRecordList ToList<T>(T[] array, Func <T, RCCSVDataRecord> converter) {
			RLCSVDataRecordList result = new RLCSVDataRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLCSVDataRecordList FromRestList<T>(RestList<T> restList, Func <T, RCCSVDataRecord> converter) {
			RLCSVDataRecordList result = new RLCSVDataRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLCSVDataRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCSVDataRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLCSVDataRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLCSVDataRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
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
		protected override OSList<RCCSVDataRecord> NewList() {
			return new RLCSVDataRecordList();
		}


	} // RLCSVDataRecordList
}
