class Car {
  final int carModelId;
  final String modelName;
  final int year;
  final int basePrice;
  final String color;

  Car({
    required this.carModelId,
    required this.modelName,
    required this.year,
    required this.basePrice,
    required this.color,
  });

  factory Car.fromJson(Map<String, dynamic> json) {
    return Car(
      carModelId: json['CarModelId'],
      modelName: json['ModelName'],
      year: json['Year'],
      basePrice: json['BasePrice'],
      color: json['Color'],
    );
  }
}
