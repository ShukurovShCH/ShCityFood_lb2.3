using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;

namespace ShCityFood
{
	public enum UserRole { Crafter, Courier, Dispatcher }

	public enum OrderStatus
	{
		New,
		InCraft,        // В сборке (Сборщик)
		ToCourier,      // Передан в доставку (Сборщик -> Курьер)
		PickedUp,       // Забран курьером (Курьер)
		OnWay,          // В пути (Курьер)
		Delivered       // Отдан (Курьер)
	}

	public class StatusItem
	{
		public OrderStatus Value { get; set; }
		public string NameRu { get; set; }
		public override string ToString()
		{
			return NameRu;
		}
	}

	public class User
	{
		public int Id { get; set; }
		public string Password { get; set; }
		public UserRole Role { get; set; }
		public bool SoundEnabled { get; set; } = true;
		public bool AnimEnabled { get; set; } = true;

		public string GetRoleRu()
		{
			switch (Role)
			{
				case UserRole.Crafter: return "Сборщик";
				case UserRole.Courier: return "Курьер";
				case UserRole.Dispatcher: return "Диспетчер";
				default: return Role.ToString();
			}
		}

		public bool CanPlaySound()
		{
			return SoundEnabled && (Role == UserRole.Crafter || Role == UserRole.Courier);
		}
	}

	public class Order
	{
		public int Id { get; set; }
		public List<string> Items { get; set; } = new List<string>();
		public string Comment { get; set; }
		public OrderStatus Status { get; set; }
		public bool IsNew { get; set; }

		public static string TranslateStatus(OrderStatus st)
		{
			switch (st)
			{
				case OrderStatus.New: return "Новый";
				case OrderStatus.InCraft: return "В сборке";
				case OrderStatus.ToCourier: return "Передан в доставку";
				case OrderStatus.PickedUp: return "Забран курьером";
				case OrderStatus.OnWay: return "В пути";
				case OrderStatus.Delivered: return "Отдан";
				default: return st.ToString();
			}
		}

		public string GetStatusRu()
		{
			return TranslateStatus(Status);
		}

		public override string ToString()
		{
			string mark = IsNew ? "[НОВЫЙ!] " : "";
			return $"{mark}Заказ #{Id} — {GetStatusRu()} ({Items.Count} поз.)";
		}
	}

	public static class MainController
	{
		public static User CurrentUser { get; private set; }
		public static List<Order> Orders { get; private set; } = new List<Order>();
		public static List<string> ChatMessages { get; private set; } = new List<string>
		{
			"Клиент: Здравствуйте! Положите, пожалуйста, побольше салфеток, но приборы 1шт."
		};
		public static List<string> Reviews { get; private set; } = new List<string>
		{
			"Заказ #101 — 5/5: Всё собрали быстро и аккуратно - холодное на горячее не ставят и тяжелое на легкое!",
			"Заказ #102 — 4/5: Курьер приехал вовремя клевый пацан мы теперь кореша, жаль не обменялись номерами."
		};

		private static List<User> _users = new List<User>
		{
			new User { Id = 0, Password = "Osm", Role = UserRole.Dispatcher },
			new User { Id = 1, Password = "Deliv", Role = UserRole.Courier },
			new User { Id = 2, Password = "Craft", Role = UserRole.Crafter }
		};

		static MainController()
		{
			Orders.Add(new Order
			{
				Id = 104,
				Items = new List<string> { "Пицца 4 сыра x1", "Pepsi без сахара 0.5 x2", "Соус сырный x3" },
				Comment = "Домофон не работает, напишите за 5 минут, я спущусь",
				Status = OrderStatus.New,
				IsNew = true
			});
			Orders.Add(new Order
			{
				Id = 105,
				Items = new List<string> { "Чикенбургер x2", "Нагенсы 6шт x2" },
				Comment = "Без лука в одном бургере!",
				Status = OrderStatus.InCraft,
				IsNew = false
			});
			Orders.Add(new Order
			{
				Id = 106,
				Items = new List<string> { "Пита куриная x2", "Сок морковный x1" },
				Comment = "Код домофона 45К",
				Status = OrderStatus.ToCourier,
				IsNew = true
			});
		}

		public static bool Auth(int id, string pass)
		{
			User user = null;
			foreach (var u in _users)
			{
				if (u.Id == id && u.Password == pass)
				{
					user = u;
					break;
				}
			}
			if (user == null) return false;
			CurrentUser = user;
			return true;
		}

		public static List<Order> GetOrdersForRole()
		{
			if (CurrentUser == null) return Orders.ToList();

			if (CurrentUser.Role == UserRole.Crafter)
			{
				var result = new List<Order>();

				foreach (var o in Orders)
				{
					if (o.Status == OrderStatus.New || o.Status == OrderStatus.InCraft || o.Status == OrderStatus.ToCourier)
					{
						result.Add(o);
					}
				}

				return result;
			}

			if (CurrentUser.Role == UserRole.Courier)
			{
				var result = new List<Order>();

				foreach (var o in Orders)
				{
					if (o.Status == OrderStatus.ToCourier || o.Status == OrderStatus.PickedUp || o.Status == OrderStatus.OnWay || o.Status == OrderStatus.Delivered)
					{
						result.Add(o);
					}
				}

				return result;
			}

			return Orders.ToList();
		}

		public static void UpdateStatus(Order order, OrderStatus newStatus)
		{
			order.Status = newStatus;
			if (newStatus != OrderStatus.New)
				order.IsNew = false;
		}

		public static void SimulateNewOrder()
		{
			int maxId = 0;
			foreach (var o in Orders)
			{
				if (o.Id > maxId)
				{
					maxId = o.Id;
				}
			}
			int nextId = maxId + 1;

			OrderStatus startStatus;
			if (CurrentUser != null && CurrentUser.Role == UserRole.Courier)
			{
				startStatus = OrderStatus.ToCourier;
			}
			else
			{
				startStatus = OrderStatus.New;
			}

			Orders.Insert(0, new Order
			{
				Id = nextId,
				Items = new List<string> { "Сет Роллов Фудзияма x1", "Имбирь и васаби x10" },
				Comment = "Оставить у двери!!! Не стучать и не долбить в дверь, пожалуйста",
				Status = startStatus,
				IsNew = true
			});

			if (CurrentUser != null && CurrentUser.CanPlaySound())
			{
				MainController.PlayOrderAlert();
			}
		}

		public static string ExportOrderToTxt(Order order)
		{
			string fileName = $"Order_{order.Id}.txt";
			var lines = new List<string>
            {
			    $"=== ГОРОДСКАЯ ЕДА | ЗАКАЗ #{order.Id} ===",
				$"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}",
				$"Статус на момент выгрузки: {order.GetStatusRu()}",
				$"Комментарий клиента: {order.Comment}",
				"------------------------------------",
				"Состав заказа:"
			};

			for (int i = 0; i < order.Items.Count; i++)
			{
				lines.Add($"{i + 1}. {order.Items[i]}");
			}

			File.WriteAllLines(fileName, lines);
			return Path.GetFullPath(fileName);
		}

		// Воспроизведение аудиосигнала по относительному пути в каталоге приложения
		public static void PlayOrderAlert()
		{
			if (CurrentUser == null || !CurrentUser.CanPlaySound()) return;

			string soundPath = "Beep.wav";
			if (System.IO.File.Exists(soundPath))
			{
				new System.Media.SoundPlayer(soundPath).Play();
			}
			else
			{
				System.Media.SystemSounds.Beep.Play(); // Запасной звук, если файл не нашли
			}
		}
	}
}
