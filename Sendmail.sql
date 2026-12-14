-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: mysql:3306
-- Létrehozás ideje: 2026. Dec 14. 10:12
-- Kiszolgáló verziója: 26.10.0
-- PHP verzió: 8.3.36

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `Sendmail`
--
CREATE DATABASE IF NOT EXISTS `Sendmail` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `Sendmail`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `emails`
--

CREATE TABLE `emails` (
  `id` char(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci NOT NULL,
  `ToMail` varchar(40) COLLATE utf8mb4_hungarian_ci DEFAULT NULL,
  `Subject` varchar(50) COLLATE utf8mb4_hungarian_ci DEFAULT NULL,
  `Body` text COLLATE utf8mb4_hungarian_ci,
  `RegTime` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `emails`
--

INSERT INTO `emails` (`id`, `ToMail`, `Subject`, `Body`, `RegTime`) VALUES
('3fbaf278-2603-4014-8252-10c26fe86b3e', 'mohacsim@kkszki.hu', 'Arabik Selyk', 'Szia Te lenni nagyon nedves és adni nékem némi Forint mert én venni akar vbuckát mert szeretni fortnite videjojátek danke bit bitto duo', '2026-12-14 11:02:12'),
('e6dc7cc2-8363-4795-a9a5-8d96eebc8edd', 'jakok@kkszki.hu', '現在有錢', 'Küldeni még pénz vagy ruha nem lenni', '2026-12-14 11:08:44');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `emails`
--
ALTER TABLE `emails`
  ADD PRIMARY KEY (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
