import 'car.dart';
import 'dealer.dart';

class DealerCar {
  final int dealerCarId;
  final int dealerId;
  final int carModelId;
  final int stock;
  final String modelName;
  final Dealer? dealer;
  final Car? carModel;

  DealerCar({
    required this.dealerCarId,
    required this.dealerId,
    required this.carModelId,
    required this.stock,
    required this.modelName,
    this.dealer,
    this.carModel,
  });

  factory DealerCar.fromJson(Map<String, dynamic> json) {
    return DealerCar(
      dealerCarId: json['DealerCarId'],
      dealerId: json['DealerId'],
      carModelId: json['CarModelId'],
      stock: json['Stock'],
      modelName: json['ModelName'],
      dealer: json['Dealer'] != null ? Dealer.fromJson(json['Dealer']) : null,
      carModel: json['CarModel'] != null ? Car.fromJson(json['CarModel']) : null,
    );
  }
}
