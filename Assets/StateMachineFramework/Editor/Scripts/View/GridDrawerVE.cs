using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace StateMachineFramework.View {
    [UxmlElement]
    public partial class GridDrawerVE : VisualElement {

        [UxmlAttribute] public float GridWidth { get; set; } = 160;
        [UxmlAttribute] public float LineWidth { get; set; } = 1;
        [UxmlAttribute] public float Divisions { get; set; } = 5;
        [UxmlAttribute] public float MinorLineWidth { get; set; } = 0.1f;
        [UxmlAttribute] public Color MajorLinesColor { get; set; } = Color.white;
        [UxmlAttribute] public Color MinorLinesColor { get; set; } = Color.black;

        static readonly CustomStyleProperty<float> gridGap = new CustomStyleProperty<float>("--grid-gap");
        static readonly CustomStyleProperty<int> gridDivisions = new CustomStyleProperty<int>("--grid-divisions");
        static readonly CustomStyleProperty<float> majorLineWidth = new CustomStyleProperty<float>("--major-line__width");
        static readonly CustomStyleProperty<Color> majorLineColor = new CustomStyleProperty<Color>("--major-line__color");

        static readonly CustomStyleProperty<float> minorLineWidth = new CustomStyleProperty<float>("--minor-line__width");
        static readonly CustomStyleProperty<Color> minorLineColor = new CustomStyleProperty<Color>("--minor-line__color");

        protected void OnStylesResolved(CustomStyleResolvedEvent evt) {

            if (evt.customStyle.TryGetValue(gridGap, out var _gap)) {
                GridWidth = _gap;
                MarkDirtyRepaint();
            }

            if (evt.customStyle.TryGetValue(gridDivisions, out var _divisions)) {
                Divisions = _divisions;
                MarkDirtyRepaint();
            }

            if (evt.customStyle.TryGetValue(majorLineWidth, out var _majorLineWidth)) {
                LineWidth = _majorLineWidth;
                MarkDirtyRepaint();
            }
            if (evt.customStyle.TryGetValue(majorLineColor, out var _majorLineColor)) {
                MajorLinesColor = _majorLineColor;
                MarkDirtyRepaint();
            }

            if (evt.customStyle.TryGetValue(minorLineWidth, out var _minorLineWidth)) {
                MinorLineWidth = _minorLineWidth;
                MarkDirtyRepaint();
            }
            if (evt.customStyle.TryGetValue(minorLineColor, out var _minorLineColor)) {
                MinorLinesColor = _minorLineColor;
                MarkDirtyRepaint();
            }
        }

        public GridDrawerVE() {
            RegisterCallback<CustomStyleResolvedEvent>(OnStylesResolved);
            generateVisualContent += GenerateVisualContent;
        }

        private void GenerateVisualContent(MeshGenerationContext context) {
            var painter = context.painter2D;
            if (GridWidth == 0)
                return;
            var majorAmount = (this.localBound.size / GridWidth);
            for (int i = 0; i < majorAmount.x; i++) {
                painter.lineWidth = LineWidth;
                painter.strokeColor = MajorLinesColor;
                var w = Vector2.right * i * GridWidth;
                MakeLine(painter, w, w + this.localBound.height * Vector2.up);

                for (int j = 0; j < Divisions - 1; j++) {
                    painter.lineWidth = MinorLineWidth;
                    painter.strokeColor = MinorLinesColor;
                    w = w + Vector2.right * (GridWidth / Divisions);
                    MakeLine(painter, w, w + this.localBound.height * Vector2.up);
                }
            }
            for (int i = 0; i < majorAmount.y; i++) {
                painter.lineWidth = LineWidth;
                painter.strokeColor = MajorLinesColor;
                var w = Vector2.up * i * GridWidth;
                MakeLine(painter, w + this.localBound.width * Vector2.right, w);

                for (int j = 0; j < Divisions - 1; j++) {
                    painter.lineWidth = MinorLineWidth;
                    painter.strokeColor = MinorLinesColor;
                    w = w + Vector2.up * (GridWidth / Divisions);
                    MakeLine(painter, w + this.localBound.width * Vector2.right, w);
                }
            }

        }
        void MakeLine(Painter2D painter, Vector2 start, Vector2 end) {
            painter.BeginPath();
            painter.LineTo(start);
            painter.LineTo(end);
            painter.Stroke();
        }

    }
}