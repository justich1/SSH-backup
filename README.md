# SshBackupApp (SSH Záloha disků)

Windows aplikace (WinForms, .NET 8), která se přes **SSH** připojí na Linux server, načte seznam disků a umožní vytvořit **komprimovaný obraz vybraného disku** pomocí `dd | gzip`. Výstup se streamuje po SSH a ukládá **lokálně na Windows** do souboru (defaultně `backup.kod`).

---

## Co to umí

- Připojení na server přes SSH (adresa + uživatel + heslo)
- Načtení disků a jejich velikostí (`lsblk`)
- Vytvoření zálohy vybraného disku:
  - na serveru běží `sudo dd if=/dev/<disk> bs=64M status=none | gzip -c`
  - data se po SSH streamují do souboru na PC
- Průběžný status v UI: zapsané MB + rychlost (MB/s)

---

## Požadavky

### Na Windows
- Windows 10/11
- **.NET 8 Desktop Runtime** (pokud spouštíš hotový build)
- Pro build: Visual Studio 2022 / `dotnet` SDK 8

### Na Linux serveru
- SSH přístup (22/tcp)
- `lsblk`, `dd`, `gzip` (běžně součást systému)
- **sudo práva k `/dev/<disk>`** (viz níže)

> Důležité: aplikace spouští `sudo dd ...` bez interaktivního terminálu.  
> Pokud `sudo` vyžaduje heslo, příkaz obvykle selže nebo „visí“. Doporučené je nastavit NOPASSWD pro `dd` (nebo používat účet, který to nepotřebuje).

---

## Instalace / spuštění

### Varianta A: Spuštění z Visual Studia
1. Otevři `SshBackupApp.sln`
2. Build / Run

### Varianta B: Build přes CLI
```bash
dotnet restore
dotnet build -c Release
```

---

## Použití

1. Vyplň:
   - **Adresa serveru** (IP / hostname)
   - **Uživatelské jméno**
   - **Heslo**
2. Klikni **Načíst disky**
3. Vyber disk ze seznamu (např. `sda - 500G`)
4. Klikni **Vybrat cestu** a zvol výstupní soubor (např. `backup.kod`)
5. Klikni **Zahájit zálohování**

Výsledný soubor je gzip stream (komprimovaný „raw“ obraz disku).

---

## Jak to funguje technicky

- Seznam disků:
  ```bash
  lsblk -o NAME,SIZE,TYPE | grep disk
  ```

- Backup příkaz:
  ```bash
  sudo dd if=/dev/<disk> bs=64M status=none | gzip -c
  ```

- Data se čtou binárně z SSH výstupu a zapisují do `FileStream` (lokálně na Windows).  
- UI průběžně ukazuje:
  - celkově zapsáno (MB)
  - rychlost (MB/s)

---

## Nastavení sudo (doporučeno)

Aby záloha fungovala bez zadávání hesla do `sudo`, nastav na serveru NOPASSWD pro `dd` (příklad):

1) Otevři sudoers (bezpečně přes `visudo`):
```bash
sudo visudo
```

2) Přidej pravidlo (uprav uživatele a cestu k dd podle systému):
```sudoers
username ALL=(root) NOPASSWD: /bin/dd
```

> Poznámka: Některé systémy mají `dd` v `/usr/bin/dd`. Ověř:
```bash
which dd
```

Bez NOPASSWD může `sudo` vracet chyby typu „a terminal is required“ nebo čekat na heslo.

---

## Bezpečnostní poznámky

- Aplikace pracuje s heslem uživatele pro SSH (zadává se do UI).
- Záloha disku (`/dev/sdX`) obsahuje kompletní data včetně citlivých informací → ukládej a přenášej bezpečně.
- Přístup k `dd` přes sudo je velmi silné oprávnění — dávej NOPASSWD jen tam, kde je to potřeba.

---

## Troubleshooting

### „Načíst disky“ nic nevrátí
- ověř, že přihlašovací údaje jsou správně
- ověř, že na serveru existuje `lsblk` a že účet má práva ho spustit

### Backup selže hned na začátku
Nejčastěji:
- `sudo` vyžaduje heslo / TTY  
  → nastav NOPASSWD pro `dd` nebo použij účet s odpovídajícími právy
- špatně zvolený disk / neexistuje `/dev/<disk>`

### Rychlost je nízká
- limituje síť, CPU na serveru (gzip), nebo disk I/O
- zvaž změnu `bs` nebo vypnutí komprese (v kódu) pokud chceš raw stream

---

## Technologie

- .NET 8 (Windows)
- WinForms
- SSH.NET (`Renci.SshNet`) – připojení a spouštění příkazů přes SSH

---
