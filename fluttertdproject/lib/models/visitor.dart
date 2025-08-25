class Visitor {
  final int? visitorId;
  final String visitorName;
  final String gender;
  final String phone;
  final String email;
  final DateTime createdDate;

  Visitor({
    this.visitorId,
    required this.visitorName,
    required this.gender,
    required this.phone,
    required this.email,
    required this.createdDate,
  });

  factory Visitor.fromJson(Map<String, dynamic> json) {
    return Visitor(
      visitorId: json['VisitorId'],
      visitorName: json['VisitorName'],
      gender: json['Gender'],
      phone: json['Phone'],
      email: json['Email'],
      createdDate: DateTime.parse(json['CreatedDate']),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'VisitorName': visitorName,
      'Gender': gender,
      'Phone': phone,
      'Email': email,
      'CreatedDate': createdDate.toIso8601String(),
    };
  }
}
