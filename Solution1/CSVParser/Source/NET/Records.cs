using System;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NssCSVParser {

	/// <summary>
	/// Structure <code>RCPersonRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPersonRecord: ISerializable, ITypedRecord<RCPersonRecord> {
		internal static readonly GlobalObjectKey IdPerson = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*Zaa+MWvv+3ARAyLUrsFK0g");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Person")]
		public STPersonStructure ssSTPerson;


		public static implicit operator STPersonStructure(RCPersonRecord r) {
			return r.ssSTPerson;
		}

		public static implicit operator RCPersonRecord(STPersonStructure r) {
			RCPersonRecord res = new RCPersonRecord(null);
			res.ssSTPerson = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCPersonRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTPerson = new STPersonStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTPerson.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTPerson.Read(r, ref index);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(RCPersonRecord r) {
			this = r;
		}


		public static bool operator == (RCPersonRecord a, RCPersonRecord b) {
			if (a.ssSTPerson != b.ssSTPerson) return false;
			return true;
		}

		public static bool operator != (RCPersonRecord a, RCPersonRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPersonRecord)) return false;
			return (this == (RCPersonRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTPerson.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public RCPersonRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTPerson = new STPersonStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTPerson", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTPerson' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTPerson = (STPersonStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTPerson.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTPerson.InternalRecursiveSave();
		}


		public RCPersonRecord Duplicate() {
			RCPersonRecord t;
			t.ssSTPerson = (STPersonStructure) this.ssSTPerson.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssSTPerson.ToXml(this, recordElem, "Person", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "person") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Person")) variable.Value = ssSTPerson; else variable.Optimized = true;
				variable.SetFieldName("person");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPerson) {
				return ssSTPerson;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTPerson.FillFromOther((IRecord) other.AttributeGet(IdPerson));
		}
		public bool IsDefault() {
			RCPersonRecord defaultStruct = new RCPersonRecord(null);
			if (this.ssSTPerson != defaultStruct.ssSTPerson) return false;
			return true;
		}
	} // RCPersonRecord
}
