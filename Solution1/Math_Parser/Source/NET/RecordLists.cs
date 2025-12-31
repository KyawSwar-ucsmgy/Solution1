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

namespace OutSystems.NssMath_Parser {

	/// <summary>
	/// RecordList type <code>RLArgumentRecordList</code> that represents a record list of
	///  <code>Argument</code>
	/// </summary>
	[Serializable()]
	public partial class RLArgumentRecordList: GenericRecordList<RCArgumentRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCArgumentRecord GetElementDefaultValue() {
			return new RCArgumentRecord("");
		}

		public T[] ToArray<T>(Func<RCArgumentRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLArgumentRecordList recordlist, Func<RCArgumentRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLArgumentRecordList(RCArgumentRecord[] array) {
			RLArgumentRecordList result = new RLArgumentRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLArgumentRecordList ToList<T>(T[] array, Func <T, RCArgumentRecord> converter) {
			RLArgumentRecordList result = new RLArgumentRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLArgumentRecordList FromRestList<T>(RestList<T> restList, Func <T, RCArgumentRecord> converter) {
			RLArgumentRecordList result = new RLArgumentRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLArgumentRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLArgumentRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLArgumentRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLArgumentRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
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
		protected override OSList<RCArgumentRecord> NewList() {
			return new RLArgumentRecordList();
		}


	} // RLArgumentRecordList
}
