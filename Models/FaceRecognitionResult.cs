using OpenCvSharp;

namespace YMH219_FaceRecognition.Models;

public sealed record FaceRecognitionResult(Rect Bounds, string Label, double SimilarityPercent);
