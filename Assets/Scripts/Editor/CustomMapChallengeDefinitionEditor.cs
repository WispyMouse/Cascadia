namespace Editor
{
    using System.Collections.Generic;
    using Cascadia.DataStructures;
    using Cascadia.Unity;
    using UnityEditor;
    using UnityEngine;

    [CustomEditor(typeof(CustomMapChallengeDefinition))]
    public class CustomMapChallengeDefinitionEditor : Editor
    {
        private SerializedProperty coordinates;
        private SerializedProperty width;
        private SerializedProperty height;

        public void OnEnable()
        {
            this.coordinates = this.serializedObject.FindProperty(nameof(CustomMapChallengeDefinition.Coordinates));
            this.width = this.serializedObject.FindProperty(nameof(CustomMapChallengeDefinition.Width));
            this.height = this.serializedObject.FindProperty(nameof(CustomMapChallengeDefinition.Height));
        }

        public override void OnInspectorGUI()
        {
            this.serializedObject.Update();
            this.DrawDefaultInspector();
            EditorGUILayout.Space(10f);

            const float rectVisualizerWidth = 400f, rectVisualizerHeight = 400f;
            int mapCellsWidth = this.width.intValue;
            int mapCellsHeight = this.height.intValue;

            if (mapCellsWidth <= 0 || mapCellsHeight <= 0)
            {
                // Shouldn't draw anything if there's nothing to draw
                return;
            }

            float tileVisualizerWidth = rectVisualizerWidth / (float)this.width.intValue;
            float tileVisualizerHeight = rectVisualizerHeight / (float)this.height.intValue;

            Rect gridArea = EditorGUILayout.GetControlRect(false, rectVisualizerHeight);
            gridArea.width = rectVisualizerWidth;
            EditorGUI.DrawRect(gridArea, Color.grey);

            for (int ii = 0, count = this.coordinates.arraySize; ii < count; ii++)
            {
                SerializedProperty coordinateIndex = this.coordinates.GetArrayElementAtIndex(ii);

                Coordinate coordinate = (Coordinate)coordinateIndex.boxedValue;

                EditorGUI.DrawRect(
                    GetTileRect(gridArea, coordinate.X, coordinate.Y, mapCellsWidth, mapCellsHeight, tileVisualizerWidth, tileVisualizerHeight),
                    Color.blueViolet);
            }

            // If the user clicks on any coordinate on the map, toggle the status of that coordinate
            // We can't do this in the above drawing steps, because that's just targeting the filled in coordinates
            for (int xx = 0; xx < mapCellsWidth; xx++)
            {
                for (int yy = 0; yy < mapCellsHeight; yy++)
                {
                    Coordinate curCoordinate = new(xx, yy);

                    Rect rectArea =
                        GetTileRect(gridArea, curCoordinate.X, curCoordinate.Y, mapCellsWidth, mapCellsHeight, tileVisualizerWidth, tileVisualizerHeight);

                    if (Event.current.type == EventType.MouseDown && rectArea.Contains(Event.current.mousePosition))
                    {
                        Event.current.Use();
                        this.AdvanceStateOfCell(curCoordinate);
                    }
                }
            }

            this.serializedObject.ApplyModifiedProperties();
        }

        private static Rect GetTileRect(Rect gridArea, int x, int y, int maxWidth, int maxHeight, float tileVisualizerWidth, float tileVisualizerHeight)
        {
            float offsetX = Mathf.Lerp(0, gridArea.width, (float)x / (float)maxWidth) + gridArea.x;

            // We have to draw this "upside down", where 0,0 is the bottom left corner rather than the top left corner
            float offsetY = Mathf.Lerp(0, gridArea.height, (float)(maxHeight - y - 1) / (float)maxHeight) + gridArea.y;

            return new(offsetX, offsetY, tileVisualizerWidth, tileVisualizerHeight);
        }

        private void AdvanceStateOfCell(Coordinate coordinate)
        {
            // Determine if this coordinate is already contained in the list of included cells
            bool doesCoordinateExistInMap = false;
            int foundArrayIndex = -1;
            for (int ii = 0; ii < this.coordinates.arraySize; ii++)
            {
                Coordinate unboxedCoordinate = (Coordinate)this.coordinates.GetArrayElementAtIndex(ii).boxedValue;
                if (coordinate == unboxedCoordinate)
                {
                    foundArrayIndex = ii;
                    doesCoordinateExistInMap = true;
                    break;
                }
            }

            if (doesCoordinateExistInMap)
            {
                // If the coordinate is already present, remove it
                this.coordinates.DeleteArrayElementAtIndex(foundArrayIndex);
            }
            else
            {
                // If the coordinate is not already present, add it
                this.coordinates.InsertArrayElementAtIndex(this.coordinates.arraySize);
                this.coordinates.GetArrayElementAtIndex(this.coordinates.arraySize - 1).boxedValue = coordinate;
            }
        }
    }
}
