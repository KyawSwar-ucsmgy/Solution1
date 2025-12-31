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

namespace OutSystems.NssListReverser {

	/// <summary>
	/// RecordList type <code>RLOutputStructureRecordList</code> that represents a record list of
	///  <code>OutputStructure</code>
	/// </summary>
	[Serializable()]
	public partial class RLOutputStructureRecordList: GenericRecordList<RCOutputStructureRecord>, IEnumerable, IEnumerator, ISerializable {
		public static void EnsureInitialized() {}

		protected override RCOutputStructureRecord GetElementDefaultValue() {
			return new RCOutputStructureRecord("");
		}

		public T[] ToArray<T>(Func<RCOutputStructureRecord, T> converter) {
			return ToArray(this, converter);
		}

		public static T[] ToArray<T>(RLOutputStructureRecordList recordlist, Func<RCOutputStructureRecord, T> converter) {
			return InnerToArray(recordlist, converter);
		}
		public static implicit operator RLOutputStructureRecordList(RCOutputStructureRecord[] array) {
			RLOutputStructureRecordList result = new RLOutputStructureRecordList();
			result.InnerFromArray(array);
			return result;
		}

		public static RLOutputStructureRecordList ToList<T>(T[] array, Func <T, RCOutputStructureRecord> converter) {
			RLOutputStructureRecordList result = new RLOutputStructureRecordList();
			result.InnerFromArray(array, converter);
			return result;
		}

		public static RLOutputStructureRecordList FromRestList<T>(RestList<T> restList, Func <T, RCOutputStructureRecord> converter) {
			RLOutputStructureRecordList result = new RLOutputStructureRecordList();
			result.InnerFromRestList(restList, converter);
			return result;
		}
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RLOutputStructureRecordList(): base() {
		}

		/// <summary>
		/// Constructor with transaction parameter
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOutputStructureRecordList(IDbTransaction trans): base(trans) {
		}

		/// <summary>
		/// Constructor with transaction parameter and alternate read method
		/// </summary>
		/// <param name="trans"> IDbTransaction Parameter</param>
		/// <param name="alternateReadDBMethod"> Alternate Read Method</param>
		[Obsolete("Use the Default Constructor and set the Transaction afterwards.")]
		public RLOutputStructureRecordList(IDbTransaction trans, ReadDBMethodDelegate alternateReadDBMethod): this(trans) {
			this.alternateReadDBMethod = alternateReadDBMethod;
		}

		/// <summary>
		/// Constructor declaration for serialization
		/// </summary>
		/// <param name="info"> SerializationInfo</param>
		/// <param name="context"> StreamingContext</param>
		public RLOutputStructureRecordList(SerializationInfo info, StreamingContext context): base(info, context) {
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
		protected override OSList<RCOutputStructureRecord> NewList() {
			return new RLOutputStructureRecordList();
		}


	} // RLOutputStructureRecordList
}
