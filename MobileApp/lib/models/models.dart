class User {
  final String id;
  final String name;
  final String email;
  final String password;
  final String role;

  User({
    required this.id,
    required this.name,
    required this.email,
    required this.password,
    required this.role,
  });

  Map<String, dynamic> toJson() => {
    'id': id,
    'name': name,
    'email': email,
    'password': password,
    'role': role,
  };

  factory User.fromJson(Map<String, dynamic> json) => User(
    id: json['id'],
    name: json['name'],
    email: json['email'],
    password: json['password'],
    role: json['role'],
  );
}

class Restaurant {
  final String id;
  final String name;
  final String description;
  final String image;
  final String deliveryTime;
  final double minimumOrder;
  final List<String> categories;

  Restaurant({
    required this.id,
    required this.name,
    required this.description,
    required this.image,
    required this.deliveryTime,
    required this.minimumOrder,
    required this.categories,
  });
}

class MenuItem {
  final String id;
  final String restaurantId;
  final String name;
  final String description;
  final double price;
  final String image;
  final String category;

  MenuItem({
    required this.id,
    required this.restaurantId,
    required this.name,
    required this.description,
    required this.price,
    required this.image,
    required this.category,
  });
}

class CartItem {
  final MenuItem menuItem;
  int quantity;

  CartItem({
    required this.menuItem,
    required this.quantity,
  });

  Map<String, dynamic> toJson() => {
    'menuItem': {
      'id': menuItem.id,
      'restaurantId': menuItem.restaurantId,
      'name': menuItem.name,
      'description': menuItem.description,
      'price': menuItem.price,
      'image': menuItem.image,
      'category': menuItem.category,
    },
    'quantity': quantity,
  };

  factory CartItem.fromJson(Map<String, dynamic> json) => CartItem(
    menuItem: MenuItem(
      id: json['menuItem']['id'],
      restaurantId: json['menuItem']['restaurantId'],
      name: json['menuItem']['name'],
      description: json['menuItem']['description'],
      price: json['menuItem']['price'],
      image: json['menuItem']['image'],
      category: json['menuItem']['category'],
    ),
    quantity: json['quantity'],
  );
}

class Order {
  final String id;
  final String userId;
  final String restaurantId;
  final String restaurantName;
  final List<CartItem> items;
  final double total;
  String status;
  final String? address;
  final String? phone;
  final String? notes;
  final DateTime createdAt;

  Order({
    required this.id,
    required this.userId,
    required this.restaurantId,
    required this.restaurantName,
    required this.items,
    required this.total,
    required this.status,
    this.address,
    this.phone,
    this.notes,
    required this.createdAt,
  });

  Map<String, dynamic> toJson() => {
    'id': id,
    'userId': userId,
    'restaurantId': restaurantId,
    'restaurantName': restaurantName,
    'items': items.map((item) => item.toJson()).toList(),
    'total': total,
    'status': status,
    'address': address,
    'phone': phone,
    'notes': notes,
    'createdAt': createdAt.toIso8601String(),
  };

  factory Order.fromJson(Map<String, dynamic> json) => Order(
    id: json['id'],
    userId: json['userId'],
    restaurantId: json['restaurantId'],
    restaurantName: json['restaurantName'],
    items: (json['items'] as List).map((item) => CartItem.fromJson(item)).toList(),
    total: json['total'],
    status: json['status'],
    address: json['address'],
    phone: json['phone'],
    notes: json['notes'],
    createdAt: DateTime.parse(json['createdAt']),
  );
}

class Review {
  final String id;
  final String userId;
  final String userName;
  final String menuItemId;
  final String restaurantId;
  final int rating;
  final String comment;
  final DateTime createdAt;

  Review({
    required this.id,
    required this.userId,
    required this.userName,
    required this.menuItemId,
    required this.restaurantId,
    required this.rating,
    required this.comment,
    required this.createdAt,
  });

  Map<String, dynamic> toJson() => {
    'id': id,
    'userId': userId,
    'userName': userName,
    'menuItemId': menuItemId,
    'restaurantId': restaurantId,
    'rating': rating,
    'comment': comment,
    'createdAt': createdAt.toIso8601String(),
  };

  factory Review.fromJson(Map<String, dynamic> json) => Review(
    id: json['id'],
    userId: json['userId'],
    userName: json['userName'],
    menuItemId: json['menuItemId'],
    restaurantId: json['restaurantId'],
    rating: json['rating'],
    comment: json['comment'],
    createdAt: DateTime.parse(json['createdAt']),
  );
}
