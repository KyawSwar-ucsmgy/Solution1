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

namespace OutSystems.NssCSVParser {

	/// <summary>
	/// RecordList type <code>RLPersonRecordList</code> that represents a record list of
	///  <code>Person</code>
	/// </summary>
	[Serializable()]
	public partial class RLPersonRecordList: GenericRecordList<RCPersonRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCPersonRecord GetElementDefaultValue() {
			return new RCPersonRecord("");
		}

		public T[] ToArray<T>(Func<RCPersonRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLPersonRecordList recordlist, Func<RCPersonRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLPersonRecordList(RCPersonRecord[] array) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLPersonRecordList ToList<T>(T[] array, Func <T, RCPersonRecord> converter) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLPersonRecordList FromRestList<T>(RestList<T> restList, Func <T, RCPersonRecord> converter) {
			RLPersonRecordList result = new RLPersonRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLPersonRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPersonRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLPersonRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLPersonRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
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
		protected override OSList<RCPersonRecord> NewList() {
			return new RLPersonRecordList();
		}


	} // RLPersonRecordList
}
