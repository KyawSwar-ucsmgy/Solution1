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

namespace OutSystems.NssMath_Parser {

	/// <summary>
	/// Structure <code>STArgumentStructure</code> that represents the Service Studio structure
	///  <code>Argument</code> <p> Description: </p>
	/// </summary>
	[Serializable()]
	public partial struct STArgumentStructure: ISerializable, ITypedRecord<STArgumentStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdVariable = GlobalObjectKey.Parse("kQBFG34e_EmxpslPzKAN5w*xkLe0n62WUm03OU_FJwxqw");
		internal static readonly GlobalObjectKey IdValue = GlobalObjectKey.Parse("kQBFG34e_EmxpslPzKAN5w*ooq7ekX0XkOAGFyLE1xUOw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Variable")]
		public string ssVariable;

		[System.Xml.Serialization.XmlElement("Value")]
		public string ssValue;


		public BitArray OptimizedAttributes;

		public STArgumentStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssVariable = "";
			ssValue = "";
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
			ssVariable = r.ReadText(index++, "Argument.Variable", "");
			ssValue = r.ReadText(index++, "Argument.Value", "");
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
		public void ReadIM(STArgumentStructure r) {
			this = r;
		}


		public static bool operator == (STArgumentStructure a, STArgumentStructure b) {
			if (a.ssVariable != b.ssVariable) return false;
			if (a.ssValue != b.ssValue) return false;
			return true;
		}

		public static bool operator != (STArgumentStructure a, STArgumentStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STArgumentStructure)) return false;
			return (this == (STArgumentStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssVariable.GetHashCode()
				^ ssValue.GetHashCode()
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

		public STArgumentStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssVariable = "";
			ssValue = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssVariable", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssVariable' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssVariable = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssValue", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssValue' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssValue = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STArgumentStructure Duplicate() {
			STArgumentStructure t;
			t.ssVariable = this.ssVariable;
			t.ssValue = this.ssValue;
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
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Variable")) VarValue.AppendAttribute(recordElem, "Variable", ssVariable, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Variable");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Value")) VarValue.AppendAttribute(recordElem, "Value", ssValue, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Value");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "variable") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Variable")) variable.Value = ssVariable; else variable.Optimized = true;
			} else if (head == "value") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Value")) variable.Value = ssValue; else variable.Optimized = true;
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
			if (key == IdVariable) {
				return ssVariable;
			} else if (key == IdValue) {
				return ssValue;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssVariable = (string) other.AttributeGet(IdVariable);
			ssValue = (string) other.AttributeGet(IdValue);
		}
		public bool IsDefault() {
			STArgumentStructure defaultStruct = new STArgumentStructure(null);
			if (this.ssVariable != defaultStruct.ssVariable) return false;
			if (this.ssValue != defaultStruct.ssValue) return false;
			return true;
		}
	} // STArgumentStructure

} // OutSystems.NssMath_Parser
