import 'package:flutter/material.dart';
import '../models/dealer_car.dart';
import '../services/dealer_car_service.dart';

class DealerCarProvider with ChangeNotifier {
  List<DealerCar> _cars = [];

  List<DealerCar> get cars => _cars;

  Future<void> fetchCarsByDealer(int dealerId) async {
    _cars = await DealerCarService.getCarsByDealer(dealerId);
    notifyListeners();
  }
}
