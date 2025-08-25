class Dealer {
  final int dealerId;
  final String dealerName;
  final String location;

  Dealer({
    required this.dealerId,
    required this.dealerName,
    required this.location,
  });

  factory Dealer.fromJson(Map<String, dynamic> json) {
    return Dealer(
      dealerId: json['DealerId'],
      dealerName: json['DealerName'],
      location: json['Location'],
    );
  }
}
