using System.Text.Json;
using Testing.Models;

namespace Testing.Helpers
{
    public class JsonTableFormatter
    {

        // build dispatcher
        public static JsonTableViewModel Build(JsonElement root, string endpoint)
        {
            if (root.ValueKind == JsonValueKind.Array)
            {
                // Decide what kind of array this is
                var first = root.EnumerateArray().FirstOrDefault();

                if (first.ValueKind == JsonValueKind.Object)
                    return BuildFromArrayOfObjects(root, endpoint);

                return BuildFromPrimitiveArray(root, endpoint);
            }

            else if (root.ValueKind == JsonValueKind.Object)
                return BuildFromSingleObject(root, endpoint);

            return new JsonTableViewModel
            {
                Endpoint = endpoint,
                Error = "Unsupported JSON type."
            };
        }

        // build for an array of json objects
        public static JsonTableViewModel BuildFromArrayOfObjects(JsonElement root, string endpoint)
        {
            var model = new JsonTableViewModel { Endpoint = endpoint };
            if (root.ValueKind != JsonValueKind.Array)
            {
                model.Error = "Expected a JSON array at the root.";
                return model;
            }

            var items = root.EnumerateArray().ToList();
            if (items.Count == 0)
                return model;

            // Still a V2 assumption: array should be objects
            if (items.First().ValueKind != JsonValueKind.Object)
            {
                model.Error = "Expected an array of JSON objects.";
                return model;
            }

            // ✅ V2 change: union of keys across all objects
            var columnsSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in items)
            {
                if (item.ValueKind != JsonValueKind.Object)
                    continue;

                foreach (var prop in item.EnumerateObject())
                    columnsSet.Add(prop.Name);
            }

            model.Columns = columnsSet
                .OrderBy(c => c, StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Rows (same approach as V1)
            foreach (var item in items)
            {
                if (item.ValueKind != JsonValueKind.Object)
                    continue;

                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var col in model.Columns)
                {
                    if (item.TryGetProperty(col, out var value))
                        row[col] = value.ValueKind == JsonValueKind.Null ? "" : value.ToString();
                    else
                        row[col] = "";
                }

                model.Rows.Add(row);
            }

            return model;
        }


        // build for a single json object
        public static JsonTableViewModel BuildFromSingleObject(JsonElement root, string endpoint)
        {
            var model = new JsonTableViewModel { Endpoint = endpoint };

            if (root.ValueKind != JsonValueKind.Object)
            {
                return new JsonTableViewModel { Error = "Not A Single Json Object" };
            }


            model.Columns = root.EnumerateObject().Select(p => p.Name).ToList();

            var row = new Dictionary<string, string>();

            foreach (var col in model.Columns) {
                if(root.TryGetProperty(col, out var value))
                {
                    row[col] = value.ValueKind == JsonValueKind.Null ? "" : value.ToString();
                }
                else
                {
                    row[col] = "";
                }
            }

            model.Rows.Add(row);
            

            return model;
        }

        // build for primitive types
        public static JsonTableViewModel BuildFromPrimitiveArray(JsonElement root, string endpoint)
        {
            var model = new JsonTableViewModel
            {
                Endpoint = endpoint,
                Columns = new List<string> { "Value" }
            };

            if (root.ValueKind != JsonValueKind.Array)
            {
                model.Error = "Expected a JSON array.";
                return model;
            }

            foreach (var item in root.EnumerateArray())
            {
                var row = new Dictionary<string, string>
                {
                    ["Value"] = item.ValueKind == JsonValueKind.Null
                        ? ""
                        : item.ToString()
                };

                model.Rows.Add(row);
            }

            return model;
        }

    }
}
