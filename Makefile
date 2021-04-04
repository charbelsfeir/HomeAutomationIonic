CC=gcc
CXX=g++ 
CFLAGS=-std=c++17 -l pthread -g -Wall -Wno-error=format-truncation -w
# LIBS=-L/usr/local/lib/libserial.so
TARGET=main
SOURCEDIR="$(shell pwd)/src"
HEADERDIR="$(shell pwd)/include"
BOOST_HEADERS=$(addprefix -I, $(wildcard ./boost/libs/*/include))
# WEBSOCKETCPP_HEADERS=$(addprefix -I, $(wildcard /usr/local/include/))
# NLOHMANN_HEADERS=$(addprefix -I, $(wildcard ./json/include))
INCLUDES= -I/usr/local/include -I/usr/include -I$(HEADERDIR) -I./boost/ -I./boost/lib $(BOOST_HEADERS) $(NLOHMANN_HEADERS)
SRCS = $(wildcard src/*.cc)
OBJS=$(SRCS:.cc=.o)
# HEADERS:=$(shell find $(HEADERDIR) -name '*.hpp')
HEADERS:=$(wildcard include/*.hpp)
x:
	@echo $(SRCS)
	@echo $(SOURCEDIR)
$(x)
all: $(TARGET)
	@echo Compiling HomeAutomation program
$(TARGET): $(SRCS)
	$(CXX) $(INCLUDES) -o $(TARGET) $(SRCS) $(CFLAGS)