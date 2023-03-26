# Continuity Test

Core fuzzing code is located in `/Fuzz/Fuzzer.cs`.

## To Pull 

```
git clone --recurse-submodules <repo link>
```

## Dependencies

The [.NET 6.0 SDK](https://dotnet.microsoft.com/en-us/download).
> note: if this has issues, you may need to install an older version from the MS site.
```bash
brew install --cask dotnet-sdk
```

[Docker](https://www.docker.com/products/docker-desktop/)
> note: I didn't use brew to install this on my machine so YMMV.
```bash
brew install docker
```

The [Supabase CLI](https://supabase.com/docs/guides/cli)
```bash
brew install supabase/tap/supabase
```

(optional) If you want to capture example requests for testing new systems: [Burp Suite](https://portswigger.net/burp/communitydownload)


## Build Fuzzer

```
cd Fuzz
dotnet build
```

## Initialize Supabase

See the [supabase local development docs](https://supabase.com/docs/guides/cli/local-development) if you run into issues.

Start supabase (this uses docker and pulls the containers the first time)
```bash
supabase start
```

Navigate to the project root `/RiverFuzz` in your terminal, and initialize the database:
```bash
supabase db reset
```

You should be all set from here. When you restart your computer you will need to re-run supabasen start.

## Getting started

First, you need to have a self hosted copy of the target application. If you run the fuzzer on a live app it _will_ try to break it, and it usually succeeds.

For testing I recommend hosting the OWASP juice shop on Docker. If you've installed docker you can run the following two commands:

```cmd
docker pull bkimminich/juice-shop
docker run --rm -p 3000:3000 bkimminich/juice-shop
```

Browse to port 3000 on localhost to confirm it is working.

## Collecting examples
_this is important to understand, but if just testing you can skip this and use the pre-saved examples for juice shop in `./Resources/JuiceShop/requests`_

The fuzzer currently learns from example requests. In the future we should switch this to using API specs.

To collect examples, install [burp community edition](https://portswigger.net/burp/communitydownload).

Start burp with the default settings, then navigate to the proxy tab. Click "open browser" to open the preconfigured proxy browser. All traffic in this browser will be intercepted and saved by burp, allowing us to use it to teach the fuzzer about your application.

Navigate to the application in the browser. Now we need to excercise all of the functionality we would like to test (this is a pain, which is why we need to switch to specs). For example in the juice shop, you might try setting up an account, adding products to the cart, and checking out.

Once you are done you can close the browser, and navigate to the proxy -> http history tab in burp. From here, you want to save an example of a call to each of the APIs that you would like to be tested. Right click on each example to find the save to file option. Save the examples to a single folder.

## Write the config

See `./Fuzz/juiceshop.json` for an example.

This file is intended to hold the "static" config options, the rest being collected in the command line arguments. Some of these should be moved to command line args, it just hasn't happened yet. The most awkward thing in this config is the `TargetEndpoints` field, which refers to the IDs of all of the endpoints that should be tested... more on these later, but there is a work item to fix this.

If testing on the juice shop, just update `Target` to point to the URL of the application. You may also want to reduce the number of generations so that your first test runs faster. Try 5 for a good starting point.

## Initialize the database and add endpoints

The fuzzer currently stores the results and example requests in a database. This is kind of pointless right now, but is important for some future features. To initialize the data run:
_Update the paths here as necessary to match where you added examples._
```cmd
dotnet run add --config juiceshop.json --format burp --path /Users/mkerr/Projects/RiverFuzz/Resources/JuiceShop/requests
```

This should print the friendly names of all the endpoints you added.

## Configure the endpoints in scope for the current run

Sometimes you do not want to run the fuzzer on all endpoints. For example, the Juice Shop hard crashes when certain requests are made to the `Deliverys` API (Max: I think? it might be order status... If you are getting hard crashes on the juice shop you can either enable verbose logging, or disable all endpoints and slowly re-add them. I will figure this out when I am back in seattle)

To obtain the list of all known endpoints and their IDs, run the command

```cmd
dotnet run list --config ./juiceshop.json

In Scope | ID | Method | URL
[ ]     1:      POST    http://100.117.194.67:3000/api/Feedbacks/
[ ]     2:      GET     http://100.117.194.67:3000/rest/user/whoami
[ ]     3:      GET     http://100.117.194.67:3000/api/Quantitys/
[ ]     4:      GET     http://100.117.194.67:3000/api/SecurityQuestions/
[ ]     5:      GET     http://100.117.194.67:3000/rest/admin/application-configuration
[ ]     6:      POST    http://100.117.194.67:3000/api/SecurityAnswers/
[ ]     7:      POST    http://100.117.194.67:3000/api/SecurityAnswers/
[*]     8:      POST    http://100.117.194.67:3000/rest/user/login
[ ]     9:      GET     http://100.117.194.67:3000/api/Deliverys
[ ]     10:     GET     http://100.117.194.67:3000/api/Challenges/?name=Score%20Board
[ ]     11:     GET     http://100.117.194.67:3000/api/Feedbacks/
...
```

This gives you a list of the imported examples, and their IDs. Edit the `TargetEndpoints` in the config file (`juiceshop.json`) to include the IDs for the endpoints you want to test in this particular run. To start, pick a small number of related endpoints (maybe 5-10) and include only those. I recommend including the login API, but leaving out things that create, edit, or delete accounts as these can be kind of noisy.

## Run the fuzzer

```cmd
dotnet run fuzz --config ./juiceshop.json
```

The fuzzer should run from here. It's pretty verbose, so don't worry if you see some warning messages. When the run completes it should print all the discovered behavior. If you don't get interesting results, try adding more endpoints. If you get ugly, long sequences that are unnecessarily complex, try running the fuzzer for longer.

## Run into issues?

Message on slack or text me. It's good, I need to understand what things don't work.













