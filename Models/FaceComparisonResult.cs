using OpenCvSharp;

namespace YMH219_FaceRecognition.Models;

public sealed record FaceComparisonResult(
    string PersonName,
    bool IsMatch,
    double SimilarityPercent,
    Rect ComparedFaceBounds);
