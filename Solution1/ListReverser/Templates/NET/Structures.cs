using System;
using System.Collections;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NssListReverser {

	/// <summary>
	/// Structure <code>STOutputStructureStructure</code> that represents the Service Studio structure
	///  <code>OutputStructure</code> <p> Description: </p>
	/// </summary>
	[Serializable()]
	public partial struct STOutputStructureStructure: ISerializable, ITypedRecord<STOutputStructureStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdStructureVariable = GlobalObjectKey.Parse("gtfr+PIZZEyNkwnlQdw4yA*O5+Zr8tTMUi+S9tL6suMhQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("StructureVariable")]
		public string ssStructureVariable;


		public BitArray OptimizedAttributes;

		public STOutputStructureStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssStructureVariable = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssStructureVariable = r.ReadText(index++, "OutputStructure.StructureVariable", "");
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
		public void ReadIM(STOutputStructureStructure r) {
			this = r;
		}


		public static bool operator == (STOutputStructureStructure a, STOutputStructureStructure b) {
			if (a.ssStructureVariable != b.ssStructureVariable) return false;
			return true;
		}

		public static bool operator != (STOutputStructureStructure a, STOutputStructureStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STOutputStructureStructure)) return false;
			return (this == (STOutputStructureStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssStructureVariable.GetHashCode()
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

		public STOutputStructureStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssStructureVariable = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssStructureVariable", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssStructureVariable' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssStructureVariable = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STOutputStructureStructure Duplicate() {
			STOutputStructureStructure t;
			t.ssStructureVariable = this.ssStructureVariable;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".StructureVariable")) VarValue.AppendAttribute(recordElem, "StructureVariable", ssStructureVariable, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "StructureVariable");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "structurevariable") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".StructureVariable")) variable.Value = ssStructureVariable; else variable.Optimized = true;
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
			if (key == IdStructureVariable) {
				return ssStructureVariable;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssStructureVariable = (string) other.AttributeGet(IdStructureVariable);
		}
		public bool IsDefault() {
			STOutputStructureStructure defaultStruct = new STOutputStructureStructure(null);
			if (this.ssStructureVariable != defaultStruct.ssStructureVariable) return false;
			return true;
		}
	} // STOutputStructureStructure

} // OutSystems.NssListReverser
