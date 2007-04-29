using System;
using System.Data;
using System.IO;

using Clifton.Tools.Data;

using Vts.UnitTest;

namespace UnitTests
{
	[TestFixture]
	public class DataTableTests
	{
		MemoryStream ms;
		RawSerializer rs;
		RawDeserializer rd;
		DataTable dt;

		[TestFixtureSetUp]
		public void FixtureSetup()
		{
			dt = new DataTable();
			dt.Columns.Add(new DataColumn("pk", typeof(Guid)));
			dt.Columns.Add(new DataColumn("LastName", typeof(string)));
			dt.Columns.Add(new DataColumn("FirstName", typeof(string)));
			dt.Columns.Add(new DataColumn("MiddleInitial", typeof(char)));
			dt.Columns["pk"].AllowDBNull = false;
			dt.Columns["LastName"].AllowDBNull = false;
			dt.Columns["FirstName"].AllowDBNull = false;
			dt.Columns["MiddleInitial"].AllowDBNull = true;

			DataRow dr=dt.NewRow();
			dr["pk"]=Guid.NewGuid();
			dr["LastName"]="Clifton";
			dr["FirstName"]="Marc";
			dr["MiddleInitial"] = DBNull.Value;
			dt.Rows.Add(dr);

			dr=dt.NewRow();
			dr["pk"]=Guid.NewGuid();
			dr["LastName"]="Clifton";
			dr["FirstName"]="Ian";
			dr["MiddleInitial"] = DBNull.Value;
			dt.Rows.Add(dr);

			dr=dt.NewRow();
			dr["pk"]=Guid.NewGuid();
			dr["LastName"]="Linder";
			dr["FirstName"]="Karen";
			dr["MiddleInitial"] = 'J';
			dt.Rows.Add(dr);

			dt.AcceptChanges();
		}

		[SetUp]
		public void Setup()
		{
			ms = new MemoryStream();
			rs = new RawSerializer(ms);
			rd = new RawDeserializer(ms);
		}

		[Test]
		public void DataTable()
		{
			rs.Serialize(dt.TableName);
			rs.Serialize(dt.Columns.Count);
			rs.Serialize(dt.Rows.Count);

			foreach (DataColumn dc in dt.Columns)
			{
				rs.Serialize(dc.ColumnName);
				rs.Serialize(dc.AllowDBNull);
				rs.Serialize(dc.DataType.AssemblyQualifiedName);
			}

			foreach (DataRow dr in dt.Rows)
			{
				foreach (DataColumn dc in dt.Columns)
				{
					if (dc.AllowDBNull)
					{
						rs.SerializeNullable(dr[dc]);
					}
					else
					{
						rs.Serialize(dr[dc]);
					}
				}
			}

			rs.Flush();
			ms.Position = 0;

			// Deserialize

			string tableName = rd.DeserializeString();
			int columns = rd.DeserializeInt();
			int rows = rd.DeserializeInt();

			Assertion.Assert(columns == 4, "Column count is wrong.");
			Assertion.Assert(rows == 3, "Row count is wrong.");

			DataTable dtIn = new DataTable();

			for (int x = 0; x < columns; x++)
			{
				string columnName = rd.DeserializeString();
				bool allowNulls = rd.DeserializeBool();
				string type = rd.DeserializeString();

				DataColumn dc = new DataColumn(columnName, Type.GetType(type));
				dc.AllowDBNull = allowNulls;
				dtIn.Columns.Add(dc);
			}

			for (int y = 0; y < rows; y++)
			{
				DataRow dr = dtIn.NewRow();

				for (int x = 0; x < columns; x++)
				{
					DataColumn dc=dtIn.Columns[x];
					object obj;

					if (dc.AllowDBNull)
					{
						obj = rd.DeserializeNullable(dc.DataType);
					}
					else
					{
						obj = rd.Deserialize(dc.DataType);
					}
				
					dr[dc] = obj;
				}

				dtIn.Rows.Add(dr);
			}

			for (int y = 0; y < rows; y++)
			{
				for (int x = 0; x < columns; x++)
				{
					Assertion.Assert(dt.Rows[y][x].Equals(dtIn.Rows[y][x]), "Deserialized data does not match serialized data");
				}
			}
		}
	}
}
