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

namespace OutSystems.NssListReverser {

	/// <summary>
	/// Structure <code>RCOutputStructureRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCOutputStructureRecord: ISerializable, ITypedRecord<RCOutputStructureRecord> {
		internal static readonly GlobalObjectKey IdOutputStructure = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*xV+1Zj__bRxXBuAknoBbpw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("OutputStructure")]
		public STOutputStructureStructure ssSTOutputStructure;


		public static implicit operator STOutputStructureStructure(RCOutputStructureRecord r) {
			return r.ssSTOutputStructure;
		}

		public static implicit operator RCOutputStructureRecord(STOutputStructureStructure r) {
			RCOutputStructureRecord res = new RCOutputStructureRecord(null);
			res.ssSTOutputStructure = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCOutputStructureRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTOutputStructure = new STOutputStructureStructure(null);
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
					ssSTOutputStructure.OptimizedAttributes = value[0];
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
			ssSTOutputStructure.Read(r, ref index);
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
		public void ReadIM(RCOutputStructureRecord r) {
			this = r;
		}


		public static bool operator == (RCOutputStructureRecord a, RCOutputStructureRecord b) {
			if (a.ssSTOutputStructure != b.ssSTOutputStructure) return false;
			return true;
		}

		public static bool operator != (RCOutputStructureRecord a, RCOutputStructureRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCOutputStructureRecord)) return false;
			return (this == (RCOutputStructureRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTOutputStructure.GetHashCode()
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

		public RCOutputStructureRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTOutputStructure = new STOutputStructureStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTOutputStructure", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTOutputStructure' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTOutputStructure = (STOutputStructureStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTOutputStructure.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTOutputStructure.InternalRecursiveSave();
		}


		public RCOutputStructureRecord Duplicate() {
			RCOutputStructureRecord t;
			t.ssSTOutputStructure = (STOutputStructureStructure) this.ssSTOutputStructure.Duplicate();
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
				ssSTOutputStructure.ToXml(this, recordElem, "OutputStructure", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "outputstructure") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".OutputStructure")) variable.Value = ssSTOutputStructure; else variable.Optimized = true;
				variable.SetFieldName("outputstructure");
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
			if (key == IdOutputStructure) {
				return ssSTOutputStructure;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTOutputStructure.FillFromOther((IRecord) other.AttributeGet(IdOutputStructure));
		}
		public bool IsDefault() {
			RCOutputStructureRecord defaultStruct = new RCOutputStructureRecord(null);
			if (this.ssSTOutputStructure != defaultStruct.ssSTOutputStructure) return false;
			return true;
		}
	} // RCOutputStructureRecord
}
